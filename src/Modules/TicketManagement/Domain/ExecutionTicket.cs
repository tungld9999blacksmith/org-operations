using System.Text.RegularExpressions;

namespace HRM.TicketManagement.Domain;

/// <summary>
/// One piece of work sent to one receiving party (ENT-ONB-002). DECLINED and DONE are final.
/// A step can have several tickets over time but only one open ticket.
/// </summary>
internal sealed partial class ExecutionTicket : AggregateRoot
{
    public const int MaxTitleLength = 200;
    public const int MaxDescriptionLength = 8000;

    private readonly List<TicketPerson> _people = [];
    private readonly List<TicketHistoryEntry> _history = [];

    private ExecutionTicket() { }

    internal ExecutionTicket(string code, TicketRequest request, DateTimeOffset defaultAcceptDue, long actorId, DateTimeOffset now)
    {
        if ((request.AssigneeId is null) == (request.DepartmentId is null))
        {
            throw new ArgumentException("A ticket goes to exactly one person or one department.", nameof(request));
        }

        Code = code;
        Title = request.Title.Trim();
        Description = request.Description.Trim();
        DescriptionSource = request.DescriptionSource;
        AiSuggestionId = request.AiSuggestionId;
        Kind = request.Kind;
        SourceModule = request.SourceModule;
        SourceRef = request.SourceRef;
        ProcessId = request.ProcessId;
        ProcessName = request.ProcessName;
        AssigneeId = request.AssigneeId;
        DepartmentId = request.DepartmentId;
        Status = request.AssigneeId is null ? TicketStatus.Sent : TicketStatus.Pending;
        AcceptDueAt = (request.AcceptDueAt ?? defaultAcceptDue).ToUniversalTime();
        DueAt = request.DueAt;
        When = request.When;
        Place = request.Place;
        CreatedAt = now;
        CreatedBy = actorId;
        _people.AddRange(request.People.Select(p => new TicketPerson(p)));
        Log(TicketAction.Created, actorId, null, now);
    }

    public string Code { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public DescriptionSource DescriptionSource { get; private set; }
    public long? AiSuggestionId { get; private set; }
    public TicketKind Kind { get; private set; }
    public TicketStatus Status { get; private set; }
    public string SourceModule { get; private set; } = string.Empty;
    public long SourceRef { get; private set; }
    public long ProcessId { get; private set; }
    public string ProcessName { get; private set; } = string.Empty;
    public long? AssigneeId { get; private set; }
    public long? DepartmentId { get; private set; }
    public DateTimeOffset? AcceptDueAt { get; private set; }
    public DateTimeOffset DueAt { get; private set; }
    public string? When { get; private set; }
    public string? Place { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public long CreatedBy { get; private set; }

    /// <summary>Set when the ticket reaches a final status (DONE or DECLINED).</summary>
    public DateTimeOffset? ClosedAt { get; private set; }
    public long? ClosedBy { get; private set; }

    public IReadOnlyCollection<TicketPerson> People => _people.AsReadOnly();
    public IReadOnlyCollection<TicketHistoryEntry> History => _history.AsReadOnly();
    public bool IsClosed => Status is TicketStatus.Done or TicketStatus.Declined;

    public Result Accept(long actorId, DateTimeOffset now)
    {
        if (Guard(TicketStatus.Pending) is { } error)
        {
            return error;
        }

        Status = TicketStatus.Accepted;
        return Changed(TicketAction.Accepted, actorId, null, now);
    }

    public Result Decline(string reason, long actorId, DateTimeOffset now)
    {
        if (Guard(TicketStatus.Pending) is { } error)
        {
            return error;
        }

        Close(TicketStatus.Declined, actorId, now);
        return Changed(TicketAction.Declined, actorId, reason.Trim(), now);
    }

    /// <summary>The department lead picks who does the work. The person does not have to accept again.</summary>
    public Result Dispatch(long assigneeId, string assigneeName, long actorId, DateTimeOffset now)
    {
        if (Guard(TicketStatus.Sent) is { } error)
        {
            return error;
        }

        Status = TicketStatus.DeptAssigned;
        AssigneeId = assigneeId;
        return Changed(TicketAction.Dispatched, actorId, assigneeName, now);
    }

    public Result Progress(string text, long actorId, DateTimeOffset now) =>
        IsClosed ? AlreadyClosed() : Changed(TicketAction.Progress, actorId, text.Trim(), now);

    /// <summary>
    /// Closes the ticket. A PROVISION ticket needs one asset code for each person (BR-ONB-05); other tickets may record codes.
    /// </summary>
    public Result Complete(IReadOnlyList<(long PersonId, string AssetCode)> assetCodes, string? note, long actorId, DateTimeOffset now)
    {
        if (Guard(TicketStatus.Accepted, TicketStatus.DeptAssigned) is { } error)
        {
            return error;
        }

        var errors = new List<Error>();
        var codes = new Dictionary<long, string>();
        foreach (var (personId, raw) in assetCodes)
        {
            var assetCode = NormalizeAssetCode(raw);
            if (_people.All(p => p.PersonId != personId))
            {
                errors.Add(new Error(ErrorCodes.ValidationFailed, "This person is not on the ticket.", $"person:{personId}"));
            }
            else if (!AssetCodePattern().IsMatch(assetCode))
            {
                errors.Add(new Error(ErrorCodes.ValidationFailed,
                    "Enter an asset code of 1 to 50 letters, digits and hyphens.", $"person:{personId}"));
            }
            else if (codes.ContainsValue(assetCode) || !codes.TryAdd(personId, assetCode))
            {
                errors.Add(new Error(ErrorCodes.ValidationFailed, "Enter one different asset code for each person.", $"person:{personId}"));
            }
        }

        if (errors.Count > 0)
        {
            return Result.Failure(ErrorCodes.ValidationFailed, errors.ToArray());
        }

        var missing = Kind == TicketKind.Provision ? _people.Where(p => !codes.ContainsKey(p.PersonId)).ToList() : [];
        if (missing.Count > 0)
        {
            return Result.Failure(ErrorCodes.AssetCodeRequired, missing
                .Select(p => new Error(ErrorCodes.AssetCodeRequired, $"Enter the asset code for {p.Name}.", $"person:{p.PersonId}"))
                .ToArray());
        }

        foreach (var person in _people.Where(p => codes.ContainsKey(p.PersonId)))
        {
            person.SetAssetCode(codes[person.PersonId]);
        }

        Close(TicketStatus.Done, actorId, now);
        return Changed(TicketAction.Completed, actorId, string.IsNullOrWhiteSpace(note) ? null : note.Trim(), now);
    }

    /// <summary>Closed by the system, for example when HR changes the owner of the step.</summary>
    public void Cancel(string reason, long actorId, DateTimeOffset now)
    {
        if (IsClosed)
        {
            return;
        }

        Close(TicketStatus.Declined, actorId, now);
        Changed(TicketAction.Cancelled, actorId, reason, now);
    }

    public void RemovePerson(long personId, string reason, long actorId, DateTimeOffset now)
    {
        if (IsClosed || _people.FirstOrDefault(p => p.PersonId == personId) is not { } person)
        {
            return;
        }

        if (_people.Count == 1)
        {
            Cancel(reason, actorId, now);
            return;
        }

        _people.Remove(person);
        Changed(TicketAction.PersonRemoved, actorId, $"{person.Name}: {reason}", now);
    }

    public void Reschedule(DateTimeOffset dueAt, string? when, long actorId, DateTimeOffset now)
    {
        if (IsClosed || (DueAt == dueAt && When == when))
        {
            return;
        }

        DueAt = dueAt;
        When = when;
        Changed(TicketAction.Rescheduled, actorId, when, now);
    }

    public static string NormalizeAssetCode(string? value) => (value ?? string.Empty).Trim().ToUpperInvariant();

    private Result? Guard(params TicketStatus[] allowed)
    {
        if (IsClosed)
        {
            return AlreadyClosed();
        }

        return allowed.Contains(Status)
            ? null
            : Result.Failure(ErrorCodes.BusinessConflict,
                new Error(ErrorCodes.BusinessConflict, "The current ticket status does not allow this action. Reload the ticket.", "status"));
    }

    private Result AlreadyClosed() => Result.Failure(ErrorCodes.TicketAlreadyClosed,
        new Error(ErrorCodes.TicketAlreadyClosed, $"Ticket {Code} is closed.", "status"));

    private void Close(TicketStatus status, long actorId, DateTimeOffset now)
    {
        Status = status;
        ClosedAt = now;
        ClosedBy = actorId;
    }

    private Result Changed(TicketAction action, long actorId, string? note, DateTimeOffset now)
    {
        Log(action, actorId, note, now);
        Version++;
        return Result.Success();
    }

    private void Log(TicketAction action, long actorId, string? note, DateTimeOffset now) =>
        _history.Add(new TicketHistoryEntry(action, actorId, note, now));

    [GeneratedRegex("^[A-Z0-9-]{1,50}$")]
    private static partial Regex AssetCodePattern();
}

internal enum TicketAction
{
    Created,
    Accepted,
    Declined,
    Dispatched,
    Progress,
    Completed,
    Cancelled,
    PersonRemoved,
    Rescheduled,
}

/// <summary>A new hire on the ticket with their own value from the step (BR-ONB-18). Names are snapshots.</summary>
internal sealed class TicketPerson : Entity
{
    private TicketPerson() { }

    internal TicketPerson(TicketPersonRequest request)
    {
        PersonId = request.PersonId;
        Name = request.Name;
        JobTitle = request.JobTitle;
        Value = request.Value;
    }

    public long PersonId { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? JobTitle { get; private set; }
    public string? Value { get; private set; }
    public string? AssetCode { get; private set; }

    internal void SetAssetCode(string assetCode) => AssetCode = assetCode;
}

internal sealed class TicketHistoryEntry : Entity
{
    private TicketHistoryEntry() { }

    internal TicketHistoryEntry(TicketAction action, long actorId, string? note, DateTimeOffset at)
    {
        Action = action;
        ActorId = actorId;
        Note = note;
        At = at;
    }

    public TicketAction Action { get; private set; }
    public long ActorId { get; private set; }
    public string? Note { get; private set; }
    public DateTimeOffset At { get; private set; }
}
