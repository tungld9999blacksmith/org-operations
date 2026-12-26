using System.Text.Json;
using HRM.Platform.Abstractions.Caching;
using HRM.Platform.Infrastructure.Observability;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace HRM.Platform.Infrastructure.Redis;

/// <summary>
/// JSON cache on Redis (ADR-021). Redis errors are treated as misses: log them, increment a metric, and do not throw to the business layer.
/// The TTL when written is given ±10% jitter so many keys do not expire at the same time.
/// </summary>
internal sealed partial class RedisCache(IConnectionMultiplexer redis, RedisKeys keys, ILogger<RedisCache> logger) : ICache
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            var value = await redis.GetDatabase().StringGetAsync(keys.Cache(key));
            if (!value.HasValue)
            {
                return default;
            }

            return JsonSerializer.Deserialize<T>(value.ToString(), Json);
        }
        catch (RedisException ex)
        {
            Degrade(ex, "get");
            return default;
        }
        catch (JsonException)
        {
            // Old data no longer matches the type: treat it as a miss; the next write replaces it.
            return default;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken cancellationToken = default)
    {
        try
        {
            var json = JsonSerializer.Serialize(value, Json);
            await redis.GetDatabase().StringSetAsync(keys.Cache(key), json, ttl);
        }
        catch (RedisException ex)
        {
            Degrade(ex, "set");
        }
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            await redis.GetDatabase().KeyDeleteAsync(keys.Cache(key));
        }
        catch (RedisException ex)
        {
            Degrade(ex, "remove");
        }
    }

    public async Task<T> GetOrSetAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> factory,
        TimeSpan ttl,
        CancellationToken cancellationToken = default)
    {
        var cached = await GetAsync<T>(key, cancellationToken);
        if (cached is not null)
        {
            return cached;
        }

        var value = await factory(cancellationToken);
        if (value is not null)
        {
            await SetAsync(key, value, Jitter(ttl), cancellationToken);
        }

        return value;
    }

    private static TimeSpan Jitter(TimeSpan ttl) =>
        TimeSpan.FromTicks((long)(ttl.Ticks * (0.9 + Random.Shared.NextDouble() * 0.2)));

    private void Degrade(Exception ex, string operation)
    {
        HrmTelemetry.CacheErrors.Add(1);
        LogDegraded(logger, operation, ex.GetType().Name);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Redis cache {Operation} failed ({ErrorType}); treated as a cache bypass")]
    private static partial void LogDegraded(ILogger logger, string operation, string errorType);
}
