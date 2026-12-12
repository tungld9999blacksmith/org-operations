namespace HRM.Platform.Abstractions.Messaging;

/// <summary>Event between modules, written to the outbox in the same transaction and then published by OutboxDispatcher.</summary>
public interface IIntegrationEvent
{
    Guid Id { get; }
    DateTimeOffset OccurredAt { get; }
}
