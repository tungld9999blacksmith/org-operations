using System.Text.Json;
using HRM.Platform.Abstractions.Messaging;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace HRM.Platform.Infrastructure.Messaging;

/// <summary>Matches the event type name (stored in the outbox) to how it is decoded and to the correct handler.</summary>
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
            ?? throw new InvalidOperationException($"The payload cannot be read as {EventType}.");

        // ADR-026: each event_type has exactly one handler. A missing or extra handler is a configuration error and must not be ignored silently.
        var handlers = services.GetServices<IIntegrationEventHandler<TEvent>>().ToList();
        if (handlers.Count != 1)
        {
            throw new InvalidOperationException($"{EventType} needs exactly one handler, found {handlers.Count}.");
        }

        await handlers[0].HandleAsync(integrationEvent, cancellationToken);
    }
}

/// <summary>Lookup table from event_type to registration. Built once at startup.</summary>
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
    /// <summary>Registers the handler of an integration event. Modules call it in Add&lt;Module&gt;Module().</summary>
    public static IServiceCollection AddIntegrationEventHandler<TEvent, THandler>(this IServiceCollection services)
        where TEvent : IIntegrationEvent
        where THandler : class, IIntegrationEventHandler<TEvent>
    {
        services.AddScoped<IIntegrationEventHandler<TEvent>, THandler>();
        services.TryAddEnumerable(ServiceDescriptor.Singleton<IIntegrationEventRegistration>(new IntegrationEventRegistration<TEvent>()));
        return services;
    }
}
