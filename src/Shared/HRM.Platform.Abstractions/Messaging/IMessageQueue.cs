namespace HRM.Platform.Abstractions.Messaging;

/// <summary>
/// Queue with consumer groups (ADR-030: Redis Streams). Used for work that must be processed at least once,
/// the consumer must be idempotent. An un-ACKed message is redelivered to the same consumer when it restarts.
/// </summary>
public interface IMessageQueue
{
    Task<string> EnqueueAsync<T>(string queue, T message, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<QueueMessage<T>>> ReadAsync<T>(
        string queue,
        string group,
        string consumer,
        int count = 10,
        CancellationToken cancellationToken = default);

    Task AcknowledgeAsync(string queue, string group, string messageId, CancellationToken cancellationToken = default);
}

public sealed record QueueMessage<T>(string Id, T Body);
