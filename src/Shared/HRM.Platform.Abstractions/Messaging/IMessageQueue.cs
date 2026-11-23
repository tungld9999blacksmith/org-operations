namespace HRM.Platform.Abstractions.Messaging;

/// <summary>
/// Hàng đợi có consumer group (ADR-030: Redis Streams). Dùng cho việc phải xử lý ít nhất một lần,
/// người tiêu thụ phải idempotent. Message chưa ACK được giao lại cho cùng consumer khi nó khởi động lại.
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
