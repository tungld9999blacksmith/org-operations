namespace HRM.Platform.Abstractions.Messaging;

/// <summary>
/// Processes integration events from the outbox. Each event type has exactly one handler (registered with
/// AddIntegrationEventHandler). The outbox is at-least-once, so handlers must be idempotent: use
/// <see cref="IIntegrationEvent.Id"/> is used as the deduplication key.
/// </summary>
public interface IIntegrationEventHandler<in TEvent> where TEvent : IIntegrationEvent
{
    Task HandleAsync(TEvent integrationEvent, CancellationToken cancellationToken);
}
