using HRM.Platform.Abstractions.Locking;
using HRM.Platform.Infrastructure.Redis;
using StackExchange.Redis;

namespace HRM.Platform.Infrastructure.Locking;

/// <summary>Khoá Redis (SET NX + hết hạn) để job nền chỉ chạy ở một instance (ADR-015, ADR-021).</summary>
internal sealed class RedisDistributedLock(IConnectionMultiplexer redis, RedisKeys keys) : IDistributedLock
{
    public async Task<IAsyncDisposable?> TryAcquireAsync(string key, TimeSpan expiry, CancellationToken cancellationToken = default)
    {
        var database = redis.GetDatabase();
        var redisKey = new RedisKey(keys.Lock(key));
        var token = Guid.NewGuid().ToString("N");

        return await database.LockTakeAsync(redisKey, token, expiry)
            ? new Releaser(database, redisKey, token)
            : null;
    }

    private sealed class Releaser(IDatabase database, RedisKey key, string token) : IAsyncDisposable
    {
        public async ValueTask DisposeAsync() => await database.LockReleaseAsync(key, token);
    }
}
