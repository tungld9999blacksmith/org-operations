namespace HRM.Platform.Abstractions.Messaging;

/// <summary>
/// Đẩy thông báo realtime tới client đang mở (ADR-030). Chỉ gọi sau khi outbox đã xử lý và commit event;
/// không đảm bảo giao nhận. Client offline đồng bộ lại qua REST.
/// </summary>
public interface IRealtimePublisher
{
    Task PublishAsync<T>(string channel, T message, CancellationToken cancellationToken = default);
}
