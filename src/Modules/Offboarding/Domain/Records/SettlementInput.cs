namespace HRM.Offboarding.Domain.Records;

internal enum SettlementLineKind
{
    WorkedDays,
    UnusedLeaveDays,
    Deduction,
    DisputedDeduction,
}

/// <summary>What Payroll needs for the final payment (<c>ofb_settlement_input</c>). Locked when it is sent (BR-OFB-09, 12, 13).</summary>
internal sealed class SettlementInput : LeaverRecord
{
    private readonly List<SettlementLine> _lines = [];

    private SettlementInput() { }

    internal SettlementInput(
        Leaver leaver, DateOnly lastWorkingDay, DateOnly paymentDueDate, IEnumerable<SettlementLine> lines, string fileKey, long actorId, DateTimeOffset now)
        : base(leaver)
    {
        LastWorkingDay = lastWorkingDay;
        PaymentDueDate = paymentDueDate;
        _lines.AddRange(lines);
        ExportFileKey = fileKey;
        LockedAt = now;
        SentAt = now;
        SentBy = actorId;
    }

    public DateOnly LastWorkingDay { get; private set; }
    public DateOnly PaymentDueDate { get; private set; }
    public string ExportFileKey { get; private set; } = string.Empty;
    public DateTimeOffset LockedAt { get; private set; }
    public DateTimeOffset SentAt { get; private set; }
    public long SentBy { get; private set; }
    public IReadOnlyCollection<SettlementLine> Lines => _lines.AsReadOnly();
}

/// <summary>One figure with its source. Calculated by code, never by AI (BR-OFB-13).</summary>
internal sealed class SettlementLine : Entity
{
    private SettlementLine() { }

    internal SettlementLine(SettlementLineKind kind, decimal value, string unit, string source)
    {
        Kind = kind;
        Value = value;
        Unit = unit;
        Source = source;
    }

    public SettlementLineKind Kind { get; private set; }
    public decimal Value { get; private set; }
    public string Unit { get; private set; } = string.Empty;
    public string Source { get; private set; } = string.Empty;

    /// <summary>Days from the employment record, then every outstanding amount. Disputed amounts stay apart (BR-OFB-09).</summary>
    public static IReadOnlyList<SettlementLine> Calculate(
        EmploymentInfo? employment, IEnumerable<Clearance> clearances, Func<long, string?> departmentName)
    {
        var lines = new List<SettlementLine>();
        if (employment is not null)
        {
            lines.Add(new SettlementLine(SettlementLineKind.WorkedDays, employment.WorkedDays, "days",
                employment.TimesheetThrough is { } through ? $"Timesheet up to {through:yyyy-MM-dd}" : "Timesheet, not closed yet"));
            lines.Add(new SettlementLine(SettlementLineKind.UnusedLeaveDays, employment.UnusedLeaveDays, "days", "Annual leave balance"));
        }

        lines.AddRange(clearances
            .Where(c => c.Status == ClearanceStatus.Outstanding)
            .OrderBy(c => c.DepartmentId)
            .Select(c => new SettlementLine(c.Disputed ? SettlementLineKind.DisputedDeduction : SettlementLineKind.Deduction, c.Amount!.Value, "VND",
                $"{departmentName(c.DepartmentId) ?? "Department"}: {c.Basis}")));
        return lines;
    }
}
