using System.Globalization;

namespace HRM.Offboarding.Domain;

internal enum NoticeUnit
{
    CalendarDays,
    WorkingDays,
}

/// <summary>Notice period by contract type (BR-OFB-01, BR-OFB-02).</summary>
internal sealed record NoticePeriod(int Days, NoticeUnit Unit, string Rule)
{
    public static NoticePeriod For(ContractType contract) => contract switch
    {
        ContractType.Indefinite => new(45, NoticeUnit.CalendarDays, "BR-OFB-01"),
        ContractType.Fixed12To36 => new(30, NoticeUnit.CalendarDays, "BR-OFB-01"),
        ContractType.Under12Months => new(3, NoticeUnit.WorkingDays, "BR-OFB-01"),
        ContractType.Probation => new(0, NoticeUnit.CalendarDays, "BR-OFB-02"),
        _ => throw new ArgumentOutOfRangeException(nameof(contract)),
    };

    /// <summary>
    /// The notice period protects against a one-sided resignation of the employee. The other reasons (contract end, agreement,
    /// retirement, company decision) follow their own procedure, which HR checks.
    /// </summary>
    public static bool AppliesTo(ResignationReason reason) => reason == ResignationReason.Resignation;

    public static DateOnly Earliest(ContractType contract, ResignationReason reason, DateOnly submittedOn) =>
        AppliesTo(reason) ? For(contract).EarliestFrom(submittedOn) : submittedOn;

    public DateOnly EarliestFrom(DateOnly submittedOn) =>
        Unit == NoticeUnit.WorkingDays ? WorkingDays.Add(submittedOn, Days) : submittedOn.AddDays(Days);

    public static Error Violation(string target, string? name, DateOnly earliest) => new(
        "BR-OFB-01",
        string.Create(CultureInfo.InvariantCulture,
            $"The earliest last working day{(name is null ? string.Empty : $" of {name}")} is {earliest:dd/MM/yyyy}. Select a later date or confirm the agreement."),
        target);
}
