using System.Text.Json.Serialization;

namespace HRM.Organization.Interfaces;

/// <summary>Contract, leave and timesheet data of employees, synchronized from the HR system. Used by Offboarding.</summary>
public interface IEmploymentRecords
{
    Task<EmploymentInfo?> FindAsync(long employeeId, CancellationToken cancellationToken);

    /// <summary>Employees without a record are left out of the result.</summary>
    Task<IReadOnlyDictionary<long, EmploymentInfo>> GetAsync(IEnumerable<long> employeeIds, CancellationToken cancellationToken);

    /// <summary>Marks the employees as left. Staged on the caller's transaction.</summary>
    Task MarkLeftAsync(IReadOnlyCollection<long> employeeIds, CancellationToken cancellationToken);
}

/// <param name="WorkedDays">Working days not paid yet, up to <paramref name="TimesheetThrough"/>.</param>
/// <param name="TimesheetThrough">Last day the timesheet is closed for; null when it was never closed.</param>
public sealed record EmploymentInfo(
    long EmployeeId, ContractType ContractType, long? ManagerId, decimal UnusedLeaveDays, int TrainingCommitments, decimal WorkedDays,
    DateOnly? TimesheetThrough);

public enum ContractType
{
    Indefinite,

    [JsonStringEnumMemberName("FIXED_12_36")]
    Fixed12To36,

    [JsonStringEnumMemberName("UNDER_12_MONTHS")]
    Under12Months,
    Probation,
}
