using HRM.Platform.Abstractions.Locking;
using HRM.Platform.Abstractions.Time;
using HRM.Platform.Infrastructure.Locking;
using HRM.Platform.Infrastructure.Time;
using HRM.Platform.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Platform.Infrastructure;

public static class PlatformServiceCollectionExtensions
{
    /// <summary>
    /// Đăng ký adapter hạ tầng dùng chung. Host gọi một lần trước các Add&lt;Module&gt;Module().
    /// Cần host đã đăng ký NpgsqlDataSource ("hrm") và Redis ("redis") qua Aspire.
    /// Sprint 1 bổ sung: pipeline behavior MediatR, ICurrentUser, IOutbox + OutboxDispatcher, IFileStorage, IEmailSender.
    /// </summary>
    public static IServiceCollection AddPlatform(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IClock, SystemClock>();
        services.AddSingleton<IDistributedLock, RedisDistributedLock>();
        services.AddHrmPersistence();
        return services;
    }
}
