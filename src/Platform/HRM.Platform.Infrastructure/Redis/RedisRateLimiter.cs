using HRM.Platform.Abstractions.RateLimiting;
using HRM.Platform.Infrastructure.Observability;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace HRM.Platform.Infrastructure.Redis;

/// <summary>
/// Fixed-window limit on Redis. Increments the counter and sets the TTL in one Lua script, so it is atomic.
/// The window starts at the first hit. If Redis fails, requests pass (fail-open) and are logged: rate limiting
/// is a protective layer, not a business rule, so it does not block users when the infrastructure fails.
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
            throw new ArgumentOutOfRangeException(nameof(limit), "limit, permits and window must be greater than 0.");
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

    [LoggerMessage(Level = LogLevel.Warning, Message = "Rate limit {Policy} Redis error ({ErrorType}); request allowed")]
    private static partial void LogFailOpen(ILogger logger, string policy, string errorType);
}
