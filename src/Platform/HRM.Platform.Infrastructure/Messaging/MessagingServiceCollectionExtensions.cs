using HRM.Platform.Abstractions.Messaging;
using HRM.Platform.Infrastructure.Http;
using HRM.Platform.Infrastructure.Observability;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Platform.Infrastructure.Messaging;

public static class MessagingServiceCollectionExtensions
{
    /// <summary>Transactional outbox (ADR-026): IOutbox ghi cùng transaction, OutboxDispatcher xử lý nền.</summary>
    public static IServiceCollection AddHrmOutbox(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<OutboxOptions>().Bind(configuration.GetSection(OutboxOptions.SectionName));
        services.AddSingleton<IntegrationEventRegistry>();
        services.AddScoped<IOutbox, EfOutbox>();
        services.AddHostedService<OutboxDispatcher>();
        return services;
    }

    /// <summary>
    /// Mã tương quan (ADR-020): middleware gắn X-Correlation-Id, outbox lưu mã vào event,
    /// HttpClient ra ngoài tự chuyển mã đi. Dùng TraceId của framework làm mặc định.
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
