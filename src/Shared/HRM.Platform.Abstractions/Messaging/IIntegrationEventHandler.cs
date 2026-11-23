namespace HRM.Platform.Abstractions.Messaging;

/// <summary>
/// Xử lý integration event từ outbox. Mỗi loại event có đúng một handler (đăng ký bằng
/// AddIntegrationEventHandler). Outbox là at-least-once nên handler phải idempotent: dùng
/// <see cref="IIntegrationEvent.Id"/> làm khoá chống trùng.
/// </summary>
public interface IIntegrationEventHandler<in TEvent> where TEvent : IIntegrationEvent
{
    Task HandleAsync(TEvent integrationEvent, CancellationToken cancellationToken);
}
