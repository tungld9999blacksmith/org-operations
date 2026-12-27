namespace HRM.Onboarding.Domain.Sessions;

/// <summary>Orientation or training session (US-ONB-13, 14). The score is out of 100; the pass score is configured (BR-ONB-13).</summary>
internal sealed class OnboardingSession : AggregateRoot
{
    public const int MaxTitleLength = 200;

    private readonly List<SessionAttendee> _attendees = [];

    private OnboardingSession() { }

    public OnboardingSession(
        string title, DateTimeOffset startAt, DateTimeOffset endAt, string? room, IEnumerable<long> caseIds, long actorId, DateTimeOffset now)
    {
        Title = title.Trim();
        StartAt = startAt.ToUniversalTime();
        EndAt = endAt.ToUniversalTime();
        Room = string.IsNullOrWhiteSpace(room) ? null : room.Trim();
        CreatedBy = actorId;
        CreatedAt = now;
        _attendees.AddRange(caseIds.Distinct().Select(id => new SessionAttendee(id)));
    }

    public string Title { get; private set; } = string.Empty;
    public DateTimeOffset StartAt { get; private set; }
    public DateTimeOffset EndAt { get; private set; }
    public string? Room { get; private set; }
    public long CreatedBy { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public IReadOnlyCollection<SessionAttendee> Attendees => _attendees.AsReadOnly();

    /// <summary>Records attendance and scores. Returns the case IDs that have used up their attempts without passing.</summary>
    public Result<IReadOnlyList<long>> Record(
        IReadOnlyList<(long CaseId, bool Present, decimal? Score)> records, decimal passScore, int maxAttempts, DateTimeOffset now)
    {
        var errors = new List<Error>();
        if (now < StartAt)
        {
            errors.Add(new Error(ErrorCodes.ValidationFailed, "Record attendance after the session has started.", "records"));
        }

        foreach (var (record, index) in records.Select((r, i) => (r, i)))
        {
            if (_attendees.All(a => a.CaseId != record.CaseId))
            {
                errors.Add(new Error(ErrorCodes.ValidationFailed, "This new hire is not on the session.", $"records[{index}].caseId"));
            }

            if (record.Score is < 0 or > 100)
            {
                errors.Add(new Error(ErrorCodes.ValidationFailed, "Enter a score from 0 to 100.", $"records[{index}].score"));
            }

            if (record is { Present: false, Score: not null })
            {
                errors.Add(new Error(ErrorCodes.ValidationFailed, "An absent person cannot have a score.", $"records[{index}].score"));
            }
        }

        if (errors.Count > 0)
        {
            return Result<IReadOnlyList<long>>.Failure(ErrorCodes.ValidationFailed, errors.ToArray());
        }

        var failed = new List<long>();
        foreach (var (caseId, present, score) in records)
        {
            var attendee = _attendees.First(a => a.CaseId == caseId);
            attendee.Record(present, score, passScore, now);
            if (attendee.PassedAt is null && attendee.Attempts >= maxAttempts)
            {
                failed.Add(caseId);
            }
        }

        Version++;
        return Result<IReadOnlyList<long>>.Success(failed);
    }
}

internal sealed class SessionAttendee : Entity
{
    private SessionAttendee() { }

    internal SessionAttendee(long caseId) => CaseId = caseId;

    public long CaseId { get; private set; }
    public bool? Present { get; private set; }
    public decimal? Score { get; private set; }

    /// <summary>Number of scored tests.</summary>
    public int Attempts { get; private set; }

    /// <summary>Attended, and passed the test when there was one.</summary>
    public DateTimeOffset? PassedAt { get; private set; }

    internal void Record(bool present, decimal? score, decimal passScore, DateTimeOffset now)
    {
        Present = present;
        if (score is not null)
        {
            // Sending the same score again corrects the sheet; it is not a new attempt.
            Attempts += Score == score ? 0 : 1;
            Score = score;
        }

        PassedAt = present && (Score is null || Score >= passScore) ? PassedAt ?? now : null;
    }
}
