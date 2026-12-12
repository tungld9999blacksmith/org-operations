namespace HRM.Platform.Abstractions.Caching;

/// <summary>
/// Redis-side cache (ADR-021): a copy only, not the source of truth. If Redis fails, every read
/// treated as a miss and falls back to the database; Redis errors are never thrown up to the business layer.
/// </summary>
public interface ICache
{
    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);

    Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken cancellationToken = default);

    Task RemoveAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>Reads the cache; on a miss calls <paramref name="factory"/> and writes the result back with a jittered TTL (prevents cache stampede).</summary>
    Task<T> GetOrSetAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> factory,
        TimeSpan ttl,
        CancellationToken cancellationToken = default);
}
