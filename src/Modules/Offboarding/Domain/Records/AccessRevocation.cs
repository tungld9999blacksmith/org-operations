namespace HRM.Offboarding.Domain.Records;

/// <summary>An account to lock (<c>ofb_access_revocation</c>, BR-OFB-06, BR-OFB-07).</summary>
internal sealed class AccessRevocation : LeaverRecord
{
    public const string EmailSystem = "Email";
    public const string CompanyAccount = "Company account";

    private AccessRevocation() { }

    /// <param name="ledgerCode">Asset code when the account comes from the asset ledger.</param>
    internal AccessRevocation(Leaver leaver, string system, string? account, string? ledgerCode, DateTimeOffset scheduledAt) : base(leaver)
    {
        System = system;
        Account = account;
        LedgerCode = ledgerCode;
        ScheduledAt = scheduledAt;
    }

    public string System { get; private set; } = string.Empty;
    public string? Account { get; private set; }
    public string? LedgerCode { get; private set; }
    public DateTimeOffset ScheduledAt { get; private set; }
    public DateTimeOffset? DoneAt { get; private set; }
    public long? DoneBy { get; private set; }
    public string? Note { get; private set; }
    public DateOnly? ForwardingUntil { get; private set; }
    public string? ForwardTo { get; private set; }
    public long? ForwardingRequestedBy { get; private set; }

    public bool IsMailbox => string.Equals(System, EmailSystem, StringComparison.OrdinalIgnoreCase);

    public Result Complete(string? note, long actorId, DateOnly today, DateOnly lastWorkingDay, DateTimeOffset now)
    {
        if (DoneAt is not null)
        {
            return Conflict("This account is already locked.");
        }

        if (today < lastWorkingDay && now < ScheduledAt)
        {
            return Conflict("The leaver still works. Lock the account on the last working day.");
        }

        DoneAt = now;
        DoneBy = actorId;
        Note = Trim(note);
        return Changed();
    }

    public void Forward(DateOnly until, string forwardTo, long actorId)
    {
        ForwardingUntil = until;
        ForwardTo = forwardTo;
        ForwardingRequestedBy = actorId;
        Version++;
    }

    /// <summary>A lock that is already done keeps its time (AC-UC-OFB-05).</summary>
    /// <param name="forwardingLimit">Last day mail forwarding may run; a later date is shortened.</param>
    public void Reschedule(DateTimeOffset scheduledAt, DateOnly? forwardingLimit = null)
    {
        if (DoneAt is not null)
        {
            return;
        }

        ScheduledAt = scheduledAt;
        if (ForwardingUntil > forwardingLimit)
        {
            ForwardingUntil = forwardingLimit;
        }

        Version++;
    }
}
