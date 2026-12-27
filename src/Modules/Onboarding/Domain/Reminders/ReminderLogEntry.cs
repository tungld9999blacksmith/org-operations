namespace HRM.Onboarding.Domain.Reminders;

/// <summary>One reminder that was sent. The unique key stops a restart from sending it twice (BR-ONB-07).</summary>
internal sealed class ReminderLogEntry : Entity
{
    private ReminderLogEntry() { }

    public ReminderLogEntry(string itemType, long itemId, DateTimeOffset dueAt, string milestone, DateTimeOffset now)
    {
        ItemType = itemType;
        ItemId = itemId;
        DueAt = dueAt;
        Milestone = milestone;
        SentAt = now;
    }

    public string ItemType { get; private set; } = string.Empty;
    public long ItemId { get; private set; }
    /// <summary>Part of the key: a new deadline starts new reminders.</summary>
    public DateTimeOffset DueAt { get; private set; }
    public string Milestone { get; private set; } = string.Empty;
    public DateTimeOffset SentAt { get; private set; }
}
