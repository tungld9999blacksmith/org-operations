namespace HRM.Platform.Abstractions.Messaging;

/// <summary>Sự kiện giữa các module, ghi vào outbox cùng transaction rồi phát bởi OutboxDispatcher.</summary>
public interface IIntegrationEvent
{
    Guid Id { get; }
    DateTimeOffset OccurredAt { get; }
}
