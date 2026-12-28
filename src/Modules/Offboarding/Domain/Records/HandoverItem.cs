namespace HRM.Offboarding.Domain.Records;

internal enum HandoverKind
{
    Project,
    Document,
    Contact,
    AdminRight,
    Other,
}

internal enum HandoverStatus
{
    Draft,
    Sent,
    Questioned,
    Returned,
    Accepted,
}

internal enum HandoverAction
{
    Confirm,
    Question,
    Return,
}

/// <summary>One thing to hand over to one receiver (<c>ofb_handover_item</c>, FEAT-OFB-002).</summary>
internal sealed class HandoverItem : LeaverRecord
{
    public const int MaxTitleLength = 200;
    public const int MaxDetailsLength = 4000;
    public const int MaxLinkLength = 1000;
    public const int MaxResponseLength = 1000;

    private readonly List<HandoverEvent> _events = [];

    private HandoverItem() { }

    internal HandoverItem(Leaver leaver, HandoverDraft draft, OffboardingSchedule schedule, DateOnly lastWorkingDay, long actorId, DateTimeOffset now)
        : base(leaver)
    {
        CreatedBy = actorId;
        Apply(draft, schedule, lastWorkingDay);
        Log("CREATED", null, actorId, now);
    }

    public HandoverKind Kind { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public long ReceiverId { get; private set; }
    public string? Details { get; private set; }
    public string? Link { get; private set; }

    /// <summary>A date chosen by the user. Without it the deadline follows the last working day.</summary>
    public DateOnly? CustomDueDate { get; private set; }
    public DateTimeOffset DueAt { get; private set; }
    public HandoverStatus Status { get; private set; }
    public string? Question { get; private set; }
    public string? ReturnReason { get; private set; }
    public DateTimeOffset? RespondedAt { get; private set; }
    public long CreatedBy { get; private set; }

    public IReadOnlyCollection<HandoverEvent> Events => _events.AsReadOnly();
    public DateTimeOffset? CompletedAt => Status == HandoverStatus.Accepted ? RespondedAt : null;

    /// <summary>Changing an item takes it back to draft: the receiver answers the new text.</summary>
    public Result Update(HandoverDraft draft, OffboardingSchedule schedule, DateOnly lastWorkingDay, long actorId, DateTimeOffset now)
    {
        if (Status is HandoverStatus.Sent or HandoverStatus.Accepted)
        {
            return Conflict(Status == HandoverStatus.Sent
                ? "The item was sent. Wait for the answer of the receiver."
                : "The receiver already accepted this item.");
        }

        Apply(draft, schedule, lastWorkingDay);
        Status = HandoverStatus.Draft;
        Log("UPDATED", null, actorId, now);
        return Changed();
    }

    /// <returns>False when the item is not a draft.</returns>
    public bool Send(long actorId, DateTimeOffset now)
    {
        if (Status != HandoverStatus.Draft)
        {
            return false;
        }

        Status = HandoverStatus.Sent;
        Question = null;
        ReturnReason = null;
        RespondedAt = null;
        Log("SENT", null, actorId, now);
        Changed();
        return true;
    }

    public Result Respond(HandoverAction action, string? text, long actorId, DateTimeOffset now)
    {
        if (Status != HandoverStatus.Sent)
        {
            return Conflict("This item does not wait for an answer.");
        }

        var note = Trim(text);
        if (action != HandoverAction.Confirm && note is null)
        {
            return Result.Failure(ErrorCodes.ValidationFailed, new Error(ErrorCodes.ValidationFailed,
                action == HandoverAction.Question ? "Enter your question." : "Enter what is missing.", "text"));
        }

        (Status, Question, ReturnReason) = action switch
        {
            HandoverAction.Confirm => (HandoverStatus.Accepted, null, null),
            HandoverAction.Question => (HandoverStatus.Questioned, note, null),
            _ => (HandoverStatus.Returned, (string?)null, note),
        };
        RespondedAt = now;
        Log(Status.ToString().ToUpperInvariant(), note, actorId, now);
        return Changed();
    }

    public void Reschedule(OffboardingSchedule schedule, DateOnly lastWorkingDay)
    {
        if (Status == HandoverStatus.Accepted)
        {
            return;
        }

        if (CustomDueDate > lastWorkingDay)
        {
            CustomDueDate = null;
        }

        DueAt = schedule.At(CustomDueDate ?? schedule.HandoverDue(lastWorkingDay));
        Version++;
    }

    private void Apply(HandoverDraft draft, OffboardingSchedule schedule, DateOnly lastWorkingDay)
    {
        Kind = draft.Kind;
        Title = draft.Title.Trim();
        ReceiverId = draft.ReceiverId;
        Details = Trim(draft.Details);
        Link = Trim(draft.Link);
        CustomDueDate = draft.DueDate;
        DueAt = schedule.At(draft.DueDate ?? schedule.HandoverDue(lastWorkingDay));
    }

    private void Log(string action, string? note, long actorId, DateTimeOffset now) => _events.Add(new HandoverEvent(action, note, actorId, now));
}

internal sealed record HandoverDraft(HandoverKind Kind, string Title, long ReceiverId, string? Details, string? Link, DateOnly? DueDate);

/// <summary>Who did what with an item, and when.</summary>
internal sealed class HandoverEvent : Entity
{
    private HandoverEvent() { }

    internal HandoverEvent(string action, string? note, long actorId, DateTimeOffset at)
    {
        Action = action;
        Note = note;
        ActorId = actorId;
        At = at;
    }

    public string Action { get; private set; } = string.Empty;
    public string? Note { get; private set; }
    public long ActorId { get; private set; }
    public DateTimeOffset At { get; private set; }
}

internal enum SessionStatus
{
    Planned,
    Done,
    Cancelled,
}

/// <summary>A meeting to transfer knowledge (<c>ofb_handover_session</c>).</summary>
internal sealed class HandoverSession : LeaverRecord
{
    private HandoverSession() { }

    internal HandoverSession(Leaver leaver, long receiverId, DateTimeOffset startAt, DateTimeOffset endAt, string? place, string? topic, long actorId)
        : base(leaver)
    {
        ReceiverId = receiverId;
        StartAt = startAt.ToUniversalTime();
        EndAt = endAt.ToUniversalTime();
        Place = Trim(place);
        Topic = Trim(topic);
        CreatedBy = actorId;
    }

    public long ReceiverId { get; private set; }
    public DateTimeOffset StartAt { get; private set; }
    public DateTimeOffset EndAt { get; private set; }
    public string? Place { get; private set; }
    public string? Topic { get; private set; }
    public long CreatedBy { get; private set; }

    public SessionStatus StatusAt(DateTimeOffset now) => EndAt <= now ? SessionStatus.Done : SessionStatus.Planned;
}
