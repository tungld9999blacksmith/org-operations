namespace HRM.Offboarding.Domain.Records;

internal enum MessageChannel
{
    Common,

    /// <summary>Never shown to leavers and handover receivers.</summary>
    Internal,
}

/// <summary>A message in the case thread (<c>ofb_message</c>).</summary>
internal sealed class CaseMessage : Entity
{
    public const int MaxLength = 2000;

    private CaseMessage() { }

    internal CaseMessage(
        long processId, MessageChannel channel, string text, string? taskCode, long authorId, string authorName, string authorRole, DateTimeOffset now)
    {
        ProcessId = processId;
        Channel = channel;
        Text = text.Trim();
        TaskCode = taskCode;
        AuthorId = authorId;
        AuthorName = authorName;
        AuthorRole = authorRole;
        CreatedAt = now;
    }

    public long ProcessId { get; private set; }
    public MessageChannel Channel { get; private set; }
    public string Text { get; private set; } = string.Empty;
    public string? TaskCode { get; private set; }
    public long AuthorId { get; private set; }
    public string AuthorName { get; private set; } = string.Empty;
    public string AuthorRole { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }
}

/// <summary>Progress posted by the owner of a tracker task (<c>ofb_task_progress</c>). The newest row of a task counts.</summary>
internal sealed class TaskProgressEntry : Entity
{
    private TaskProgressEntry() { }

    internal TaskProgressEntry(long processId, string taskCode, int percent, string? result, string? note, long actorId, DateTimeOffset now)
    {
        ProcessId = processId;
        TaskCode = taskCode;
        Percent = percent;
        Result = string.IsNullOrWhiteSpace(result) ? null : result.Trim();
        Note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
        ActorId = actorId;
        At = now;
    }

    public long ProcessId { get; private set; }
    public string TaskCode { get; private set; } = string.Empty;
    public int Percent { get; private set; }
    public string? Result { get; private set; }
    public string? Note { get; private set; }
    public long ActorId { get; private set; }
    public DateTimeOffset At { get; private set; }
}

internal enum LibraryKind
{
    Import,
    Export,
}

/// <summary>An imported or exported document of the case (<c>ofb_library_item</c>). Exports hold their text or a file key.</summary>
internal sealed class LibraryItem : Entity
{
    public const int MaxNameLength = 255;

    private LibraryItem() { }

    internal static LibraryItem Import(long processId, string docType, string name, string fileKey, long actorId, DateTimeOffset now) =>
        new(processId, LibraryKind.Import, docType, name, null, fileKey, false, actorId, now);

    internal static LibraryItem Export(
        long processId, string docType, string name, string? content, string? fileKey, bool aiGenerated, long actorId, DateTimeOffset now) =>
        new(processId, LibraryKind.Export, docType, name, content, fileKey, aiGenerated, actorId, now);

    private LibraryItem(
        long processId, LibraryKind kind, string docType, string name, string? content, string? fileKey, bool aiGenerated, long createdBy,
        DateTimeOffset createdAt)
    {
        ProcessId = processId;
        Kind = kind;
        DocType = docType;
        Name = name.Length > MaxNameLength ? name[..MaxNameLength] : name;
        Content = content;
        FileKey = fileKey;
        AiGenerated = aiGenerated;
        CreatedBy = createdBy;
        CreatedAt = createdAt;
    }

    public long ProcessId { get; private set; }
    public LibraryKind Kind { get; private set; }
    public string DocType { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string? Content { get; private set; }
    public string? FileKey { get; private set; }
    public bool AiGenerated { get; private set; }
    public long CreatedBy { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
}

/// <summary>A reminder that was sent (<c>ofb_reminder_log</c>), so a restart does not send it twice.</summary>
internal sealed class ReminderEntry : Entity
{
    private ReminderEntry() { }

    internal ReminderEntry(string itemType, long itemId, DateTimeOffset dueAt, string milestone, DateTimeOffset sentAt)
    {
        ItemType = itemType;
        ItemId = itemId;
        DueAt = dueAt;
        Milestone = milestone;
        SentAt = sentAt;
    }

    public string ItemType { get; private set; } = string.Empty;
    public long ItemId { get; private set; }

    /// <summary>Part of the key: a new deadline starts new reminders.</summary>
    public DateTimeOffset DueAt { get; private set; }
    public string Milestone { get; private set; } = string.Empty;
    public DateTimeOffset SentAt { get; private set; }
}
