using HRM.Platform.Abstractions.Locking;
using HRM.Platform.Abstractions.Security;
using HRM.Platform.Abstractions.Time;
using HRM.Platform.Infrastructure.Errors;
using HRM.Platform.Infrastructure.Http;
using HRM.Platform.Infrastructure.Locking;
using HRM.Platform.Infrastructure.Messaging;
using HRM.Platform.Infrastructure.Pipeline;
using HRM.Platform.Infrastructure.Redis;
using HRM.Platform.Infrastructure.Security;
using HRM.Platform.Infrastructure.Storage;
using HRM.Platform.Infrastructure.Time;
using HRM.Platform.Persistence;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace HRM.Platform.Infrastructure;

public static class PlatformServiceCollectionExtensions
{
    /// <summary>
    /// Đăng ký adapter hạ tầng dùng chung. Host gọi một lần trước các Add&lt;Module&gt;Module().
    /// Cần host đã đăng ký NpgsqlDataSource ("hrm") và Redis ("redis") qua Aspire.
    /// Gồm: đồng hồ, Redis (khoá, cache, rate limit, pub/sub, queue), outbox và dispatcher, kho tệp, mã tương quan.
    /// Chưa có: IEmailSender (adapter Microsoft Graph, Sprint 1 và sau).
    /// </summary>
    public static IServiceCollection AddPlatform(
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.AddSingleton<IClock, SystemClock>();
        services.AddHrmRedis();
        services.AddSingleton<IDistributedLock, RedisDistributedLock>();

        // Mã tương quan, outbox (ghi cùng transaction, ADR-026), kho tệp (ADR-008).
        services.AddHrmCorrelation();
        services.AddHrmOutbox(configuration);
        services.AddHrmStorage(configuration);

        // Người gọi: lấy từ HttpContext (ICurrentUser) và xác thực (JWT hoặc DevHeader khi bật cho dev).
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpCurrentUser>();
        services.AddHrmAuthentication(configuration, environment);

        // Pipeline MediatR: kiểm tra FluentValidation trước handler (ADR-014).
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        // Lỗi → Problem Details (errorCode, traceId).
        services.AddProblemDetails();
        services.AddExceptionHandler<HrmExceptionHandler>();

        services.AddHrmPersistence();
        return services;
    }

    /// <summary>Host gọi sau Build() để bật bộ xử lý lỗi toàn cục.</summary>
    public static IApplicationBuilder UseHrmErrorHandling(this IApplicationBuilder app) =>
        app.UseExceptionHandler();

    /// <summary>Host gọi sớm trong pipeline (trước UseHrmErrorHandling) để log và lỗi đều có X-Correlation-Id.</summary>
    public static IApplicationBuilder UseHrmCorrelation(this IApplicationBuilder app) =>
        app.UseHrmCorrelationId();
}
