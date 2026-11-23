namespace HRM.Platform.Persistence.Outbox;

/// <summary>
/// Một dòng trong <c>hrm.shared_outbox_message</c>. Ghi trong cùng transaction với dữ liệu nghiệp vụ (ADR-026),
/// được <c>OutboxDispatcher</c> lấy ra và xử lý sau khi commit.
/// </summary>
public sealed class OutboxMessage
{
    private OutboxMessage()
    {
    }

    /// <summary>Khoá kỹ thuật (bigint identity, ADR-013).</summary>
    public long Id { get; private set; }

    /// <summary>Id của integration event; handler dùng làm khoá chống trùng (at-least-once).</summary>
    public Guid EventId { get; private set; }

    /// <summary>Tên đầy đủ của kiểu event; dùng để chọn handler.</summary>
    public string EventType { get; private set; } = "";

    public int SchemaVersion { get; private set; }

    /// <summary>JSON của event. Chỉ chứa id và dữ liệu tối thiểu, không chứa dữ liệu cá nhân thừa.</summary>
    public string Payload { get; private set; } = "";

    /// <summary>Khoá nghiệp vụ tuỳ chọn, duy nhất khi có giá trị; chặn ghi trùng cùng một việc.</summary>
    public string? DedupKey { get; private set; }

    public string Status { get; private set; } = OutboxStatus.Pending;

    public int Attempts { get; private set; }

    public DateTimeOffset NextAttemptAt { get; private set; }

    public DateTimeOffset? LeaseUntil { get; private set; }

    /// <summary>Chỉ tên lớp lỗi, không đưa thông báo lỗi (có thể chứa dữ liệu) vào CSDL.</summary>
    public string? LastErrorType { get; private set; }

    public DateTimeOffset CreatedAt { get; private set; }

    public DateTimeOffset? ProcessedAt { get; private set; }

    public string? CorrelationId { get; private set; }

    public string? TraceId { get; private set; }

    public static OutboxMessage Create(
        Guid eventId,
        string eventType,
        int schemaVersion,
        string payload,
        string? dedupKey,
        DateTimeOffset now,
        string? correlationId,
        string? traceId) =>
        new()
        {
            EventId = eventId,
            EventType = eventType,
            SchemaVersion = schemaVersion,
            Payload = payload,
            DedupKey = dedupKey,
            Status = OutboxStatus.Pending,
            Attempts = 0,
            NextAttemptAt = now,
            CreatedAt = now,
            CorrelationId = correlationId,
            TraceId = traceId,
        };
}
