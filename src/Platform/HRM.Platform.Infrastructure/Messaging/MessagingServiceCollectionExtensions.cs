using HRM.Platform.Abstractions.Messaging;
using HRM.Platform.Infrastructure.Http;
using HRM.Platform.Infrastructure.Observability;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Platform.Infrastructure.Messaging;

public static class MessagingServiceCollectionExtensions
{
    /// <summary>Transactional outbox (ADR-026): IOutbox writes in the same transaction, OutboxDispatcher processes in the background.</summary>
    public static IServiceCollection AddHrmOutbox(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<OutboxOptions>().Bind(configuration.GetSection(OutboxOptions.SectionName));
        services.AddSingleton<IntegrationEventRegistry>();
        services.AddScoped<IOutbox, EfOutbox>();
        services.AddHostedService<OutboxDispatcher>();
        return services;
    }

    /// <summary>
    /// Correlation id (ADR-020): middleware attaches X-Correlation-Id, the outbox stores the id in the event,
    /// Outgoing HttpClient forwards the id automatically. Uses the framework's TraceId by default.
    /// </summary>
    public static IServiceCollection AddHrmCorrelation(this IServiceCollection services)
    {
        services.AddSingleton<CorrelationIdAccessor>();
        services.AddSingleton<HRM.Platform.Abstractions.Observability.ICorrelationIdAccessor>(sp => sp.GetRequiredService<CorrelationIdAccessor>());
        services.AddTransient<CorrelationIdDelegatingHandler>();
        services.ConfigureHttpClientDefaults(http => http.AddHttpMessageHandler<CorrelationIdDelegatingHandler>());
        return services;
    }
}
