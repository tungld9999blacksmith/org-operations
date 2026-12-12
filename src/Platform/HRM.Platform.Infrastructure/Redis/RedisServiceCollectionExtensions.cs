using HRM.Platform.Abstractions.Caching;
using HRM.Platform.Abstractions.Messaging;
using HRM.Platform.Abstractions.RateLimiting;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Platform.Infrastructure.Redis;

public static class RedisServiceCollectionExtensions
{
    /// <summary>
    /// Redis toolkit (ADR-021, ADR-030). Requires an IConnectionMultiplexer registered by the host through Aspire
    /// (AddRedisDistributedCache("redis")). The distributed lock (IDistributedLock) is registered in AddPlatform.
    /// </summary>
    public static IServiceCollection AddHrmRedis(this IServiceCollection services)
    {
        services.AddSingleton(new RedisKeys());
        services.AddSingleton<ICache, RedisCache>();
        services.AddSingleton<IRateLimiter, RedisRateLimiter>();
        services.AddSingleton<IRealtimePublisher, RedisRealtimePublisher>();
        services.AddSingleton<IMessageQueue, RedisStreamQueue>();
        return services;
    }
}
