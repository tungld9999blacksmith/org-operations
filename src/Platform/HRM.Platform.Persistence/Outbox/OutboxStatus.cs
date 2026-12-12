namespace HRM.Platform.Persistence.Outbox;

/// <summary>Values stored in the <c>status</c> column (ADR-026). Stored as strings so they can be read directly in the database.</summary>
public static class OutboxStatus
{
    /// <summary>Waiting to be dispatched, or failed and waiting for the next attempt (see <c>next_attempt_at</c>).</summary>
    public const string Pending = "PENDING";

    public const string Succeeded = "SUCCEEDED";

    /// <summary>Exceeded the attempt limit; kept for investigation, with an operator requeue action.</summary>
    public const string Dead = "DEAD";
}
