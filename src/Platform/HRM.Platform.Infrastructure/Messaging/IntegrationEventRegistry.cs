using System.Text.Json;
using HRM.Platform.Abstractions.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HRM.Platform.Infrastructure.Messaging;

/// <summary>Khớp tên kiểu event (lưu trong outbox) với cách giải mã và gọi đúng handler.</summary>
internal interface IIntegrationEventRegistration
{
    string EventType { get; }

    Task InvokeAsync(string payload, IServiceProvider services, CancellationToken cancellationToken);
}

internal sealed class IntegrationEventRegistration<TEvent> : IIntegrationEventRegistration
    where TEvent : IIntegrationEvent
{
    public string EventType { get; } = typeof(TEvent).FullName!;

    public async Task InvokeAsync(string payload, IServiceProvider services, CancellationToken cancellationToken)
    {
        var integrationEvent = JsonSerializer.Deserialize<TEvent>(payload, IntegrationEventJson.Options)
            ?? throw new InvalidOperationException($"Payload không đọc được thành {EventType}.");

        // ADR-026: mỗi event_type có đúng một handler. Thiếu hoặc thừa đều là lỗi cấu hình, không bỏ qua im lặng.
        var handlers = services.GetServices<IIntegrationEventHandler<TEvent>>().ToList();
        if (handlers.Count != 1)
        {
            throw new InvalidOperationException($"{EventType} cần đúng một handler, hiện có {handlers.Count}.");
        }

        await handlers[0].HandleAsync(integrationEvent, cancellationToken);
    }
}

/// <summary>Bảng tra cứu event_type → đăng ký. Dựng một lần khi khởi động.</summary>
internal sealed class IntegrationEventRegistry
{
    private readonly Dictionary<string, IIntegrationEventRegistration> _byType;

    public IntegrationEventRegistry(IEnumerable<IIntegrationEventRegistration> registrations)
    {
        _byType = registrations.ToDictionary(r => r.EventType, StringComparer.Ordinal);
    }

    public bool TryGet(string eventType, out IIntegrationEventRegistration registration) =>
        _byType.TryGetValue(eventType, out registration!);
}

public static class IntegrationEventHandlerServiceCollectionExtensions
{
    /// <summary>Đăng ký handler của một integration event. Module gọi trong Add&lt;Module&gt;Module().</summary>
    public static IServiceCollection AddIntegrationEventHandler<TEvent, THandler>(this IServiceCollection services)
        where TEvent : IIntegrationEvent
        where THandler : class, IIntegrationEventHandler<TEvent>
    {
        services.AddScoped<IIntegrationEventHandler<TEvent>, THandler>();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IIntegrationEventRegistration>(new IntegrationEventRegistration<TEvent>()));
        return services;
    }
}
