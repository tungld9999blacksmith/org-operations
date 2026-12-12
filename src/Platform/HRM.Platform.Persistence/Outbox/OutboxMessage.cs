namespace HRM.Platform.Persistence.Outbox;

/// <summary>
/// One row in <c>hrm.shared_outbox_message</c>. Written in the same transaction as the business data (ADR-026),
/// picked up by <c>OutboxDispatcher</c> and processed after commit.
/// </summary>
public sealed class OutboxMessage
{
    private OutboxMessage()
    {
    }

    /// <summary>Technical key (bigint identity, ADR-013).</summary>
    public long Id { get; private set; }

    /// <summary>Id of the integration event; the handler uses it as the deduplication key (at-least-once).</summary>
    public Guid EventId { get; private set; }

    /// <summary>Full name of the event type; used to select the handler.</summary>
    public string EventType { get; private set; } = "";

    public int SchemaVersion { get; private set; }

    /// <summary>Event JSON. Contains only the id and minimal data, with no unnecessary personal data.</summary>
    public string Payload { get; private set; } = "";

    /// <summary>Optional business key, unique when it has a value; blocks duplicate writes of the same task.</summary>
    public string? DedupKey { get; private set; }

    public string Status { get; private set; } = OutboxStatus.Pending;

    public int Attempts { get; private set; }

    public DateTimeOffset NextAttemptAt { get; private set; }

    public DateTimeOffset? LeaseUntil { get; private set; }

    /// <summary>Stores only the exception type name, not the error message (it may contain data), in the database.</summary>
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
