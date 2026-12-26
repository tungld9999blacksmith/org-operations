using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace HRM.Platform.Infrastructure.Observability;

/// <summary>
/// ActivitySource and Meter of the platform. Names start with "HRM." so HRM.ServiceDefaults collects them automatically (ADR-020).
/// Do not put business content or personal data into tags.
/// </summary>
public static class HrmTelemetry
{
    public const string SourceName = "HRM.Platform";

    public static readonly ActivitySource Source = new(SourceName);

    private static readonly Meter Meter = new(SourceName);

    public static readonly Counter<long> OutboxDispatched = Meter.CreateCounter<long>("hrm.outbox.dispatched", description: "Number of outbox events processed successfully");

    public static readonly Counter<long> OutboxFailed = Meter.CreateCounter<long>("hrm.outbox.failed", description: "Number of failed outbox attempts (will be retried)");

    public static readonly Counter<long> OutboxDead = Meter.CreateCounter<long>("hrm.outbox.dead", description: "Number of outbox events moved to DEAD");

    public static readonly Counter<long> CacheErrors = Meter.CreateCounter<long>("hrm.redis.errors", description: "Redis errors treated as a miss/ignored");
}
