namespace HRM.Platform.Persistence.Audit;

/// <summary>One row of <c>shared_audit_log</c>. Append-only: there is no update or delete path.</summary>
public sealed class AuditLogEntry
{
    private AuditLogEntry() { }

    public AuditLogEntry(DateTimeOffset at, long actorId, string action, string entityType, long? entityId, string? detail, bool onBehalf, string? traceId)
    {
        At = at;
        ActorId = actorId;
        Action = action;
        EntityType = entityType;
        EntityId = entityId;
        Detail = detail is { Length: > MaxDetailLength } ? detail[..MaxDetailLength] : detail;
        OnBehalf = onBehalf;
        TraceId = traceId;
    }

    public const int MaxDetailLength = 1000;

    public long Id { get; private set; }
    public DateTimeOffset At { get; private set; }

    /// <summary>0 when a background job acts.</summary>
    public long ActorId { get; private set; }
    public string Action { get; private set; } = string.Empty;
    public string EntityType { get; private set; } = string.Empty;
    public long? EntityId { get; private set; }
    public string? Detail { get; private set; }
    public bool OnBehalf { get; private set; }
    public string? TraceId { get; private set; }
}
