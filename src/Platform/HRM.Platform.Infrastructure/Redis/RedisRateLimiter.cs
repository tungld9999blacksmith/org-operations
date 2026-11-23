using HRM.Platform.Abstractions.RateLimiting;
using HRM.Platform.Infrastructure.Observability;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace HRM.Platform.Infrastructure.Redis;

/// <summary>
/// Giới hạn cửa sổ cố định trên Redis. Tăng bộ đếm và đặt TTL trong một lệnh Lua nên atomic.
/// Cửa sổ bắt đầu từ lần hit đầu tiên. Redis lỗi thì cho qua (fail-open) và ghi log: giới hạn tần suất
/// là lớp bảo vệ, không phải quy tắc nghiệp vụ, nên không chặn người dùng khi hạ tầng hỏng.
/// </summary>
internal sealed partial class RedisRateLimiter(IConnectionMultiplexer redis, RedisKeys keys, ILogger<RedisRateLimiter> logger) : IRateLimiter
{
    private static readonly LuaScript Acquire = LuaScript.Prepare("""
        local current = redis.call('INCRBY', @key, @permits)
        if current == tonumber(@permits) then
            redis.call('PEXPIRE', @key, @window_ms)
        end
        local ttl = redis.call('PTTL', @key)
        return {current, ttl}
        """);

    public async Task<RateLimitResult> TryAcquireAsync(
        string policy,
        string identity,
        int limit,
        TimeSpan window,
        int permits = 1,
        CancellationToken cancellationToken = default)
    {
        if (limit <= 0 || permits <= 0 || window <= TimeSpan.Zero)
        {
            throw new ArgumentOutOfRangeException(nameof(limit), "limit, permits và window phải lớn hơn 0.");
        }

        try
        {
            var key = keys.RateLimit(policy, identity);
            var result = await redis.GetDatabase().ScriptEvaluateAsync(Acquire, new
            {
                key = (RedisKey)key,
                permits = (RedisValue)permits,
                window_ms = (RedisValue)(long)window.TotalMilliseconds,
            });

            var values = (RedisValue[])result!;
            var current = (long)values[0];
            var ttlMs = (long)values[1];

            var allowed = current <= limit;
            var remaining = (int)Math.Max(0, limit - current);
            var retryAfter = allowed ? TimeSpan.Zero : ttlMs > 0 ? TimeSpan.FromMilliseconds(ttlMs) : window;
            return new RateLimitResult(allowed, remaining, retryAfter);
        }
        catch (RedisException ex)
        {
            HrmTelemetry.CacheErrors.Add(1);
            LogFailOpen(logger, policy, ex.GetType().Name);
            return new RateLimitResult(true, limit, TimeSpan.Zero);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Giới hạn tần suất {Policy} lỗi Redis ({ErrorType}); cho qua")]
    private static partial void LogFailOpen(ILogger logger, string policy, string errorType);
}
