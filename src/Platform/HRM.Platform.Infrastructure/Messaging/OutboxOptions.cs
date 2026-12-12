namespace HRM.Platform.Infrastructure.Messaging;

/// <summary>The "Outbox" section of the configuration. Default values match ADR-026 (proposed, configurable per environment).</summary>
public sealed class OutboxOptions
{
    public const string SectionName = "Outbox";

    /// <summary>When disabled, the dispatcher does not run; events are still written to the table.</summary>
    public bool Enabled { get; init; } = true;

    /// <summary>Periodic scan interval when there is no work left (safety net).</summary>
    public TimeSpan PollInterval { get; init; } = TimeSpan.FromSeconds(2);

    public int BatchSize { get; init; } = 50;

    /// <summary>How long a claim is held; after it expires the row can be claimed again (at-least-once).</summary>
    public TimeSpan Lease { get; init; } = TimeSpan.FromMinutes(1);

    /// <summary>Maximum number of attempts before moving to DEAD.</summary>
    public int MaxAttempts { get; init; } = 8;

    public TimeSpan BaseBackoff { get; init; } = TimeSpan.FromSeconds(5);

    public TimeSpan MaxBackoff { get; init; } = TimeSpan.FromMinutes(30);

    /// <summary>Deletes SUCCEEDED events processed longer ago than this period (ADR-026: 7 days).</summary>
    public TimeSpan SucceededRetention { get; init; } = TimeSpan.FromDays(7);

    public TimeSpan CleanupInterval { get; init; } = TimeSpan.FromHours(1);
}
