using HRM.Platform.Abstractions.Caching;
using HRM.Platform.Abstractions.Messaging;
using HRM.Platform.Abstractions.RateLimiting;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Platform.Infrastructure.Redis;

public static class RedisServiceCollectionExtensions
{
    /// <summary>
    /// Bộ công cụ Redis (ADR-021, ADR-030). Cần IConnectionMultiplexer do host đăng ký qua Aspire
    /// (AddRedisDistributedCache("redis")). Khoá phân tán (IDistributedLock) đăng ký trong AddPlatform.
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
