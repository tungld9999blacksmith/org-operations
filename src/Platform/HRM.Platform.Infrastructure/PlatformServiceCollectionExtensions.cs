using HRM.Platform.Abstractions.Audit;
using HRM.Platform.Infrastructure.Audit;
using HRM.Platform.Infrastructure.Email;
using HRM.Platform.Infrastructure.Ocr;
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
    /// Registers the shared infrastructure adapters. The host calls it once before the Add&lt;Module&gt;Module() calls.
    /// Requires the host to have registered NpgsqlDataSource ("hrm") and Redis ("redis") through Aspire.
    /// Includes: clock, Redis (locks, cache, rate limit, pub/sub, queue), outbox and dispatcher, file storage, correlation id.
    /// Email and OCR adapters are chosen by configuration; OCR has no real engine yet (see IDocumentOcr).
    /// </summary>
    public static IServiceCollection AddPlatform(
        this IServiceCollection services, IConfiguration configuration, IHostEnvironment environment)
    {
        services.AddSingleton<IClock, SystemClock>();
        services.AddHrmRedis();
        services.AddSingleton<IDistributedLock, RedisDistributedLock>();

        // Correlation id, outbox (written in the same transaction, ADR-026), file storage (ADR-008).
        services.AddHrmCorrelation();
        services.AddHrmOutbox(configuration);
        services.AddHrmStorage(configuration);
        services.AddHrmEmail(configuration, environment);
        services.AddHrmOcr(configuration, environment);
        services.AddScoped<IAuditLog, EfAuditLog>();

        // Caller: taken from HttpContext (ICurrentUser) and authentication (JWT, or DevHeader when enabled for development).
        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, HttpCurrentUser>();
        services.AddHrmAuthentication(configuration, environment);

        // MediatR pipeline: FluentValidation runs before the handler (ADR-014).
        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));

        // Errors → Problem Details (errorCode, traceId).
        services.AddProblemDetails();
        services.AddExceptionHandler<HrmExceptionHandler>();

        services.AddHrmPersistence();
        return services;
    }

    /// <summary>The host calls this after Build() to enable the global error handler.</summary>
    public static IApplicationBuilder UseHrmErrorHandling(this IApplicationBuilder app) =>
        app.UseExceptionHandler();

    /// <summary>The host calls this early in the pipeline (before UseHrmErrorHandling) so logs and errors include X-Correlation-Id.</summary>
    public static IApplicationBuilder UseHrmCorrelation(this IApplicationBuilder app) =>
        app.UseHrmCorrelationId();
}
