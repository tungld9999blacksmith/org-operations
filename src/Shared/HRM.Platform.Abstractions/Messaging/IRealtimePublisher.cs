namespace HRM.Platform.Abstractions.Messaging;

/// <summary>
/// Pushes realtime notifications to open clients (ADR-030). Call only after the outbox has processed and committed the event;
/// delivery is not guaranteed. Offline clients resync over REST.
/// </summary>
public interface IRealtimePublisher
{
    Task PublishAsync<T>(string channel, T message, CancellationToken cancellationToken = default);
}
