namespace HRM.Organization.Interfaces;

/// <summary>Read access to employees, departments and busy calendars for other modules (ADR-025).</summary>
public interface IOrganizationDirectory
{
    Task<EmployeeInfo?> FindEmployeeAsync(long userId, CancellationToken cancellationToken);

    /// <summary>Unknown ids are left out of the result.</summary>
    Task<IReadOnlyDictionary<long, EmployeeInfo>> GetEmployeesAsync(IEnumerable<long> userIds, CancellationToken cancellationToken);

    Task<IReadOnlyList<DepartmentInfo>> ListDepartmentsAsync(CancellationToken cancellationToken);

    /// <summary>Active employees with their busy slots that overlap the window.</summary>
    Task<IReadOnlyList<EmployeeAvailability>> GetAvailabilityAsync(
        DateTimeOffset from, DateTimeOffset to, long? departmentId, CancellationToken cancellationToken);
}

/// <param name="IsLead">Head of the department: dispatches its tickets and receives escalations.</param>
/// <param name="IsActive">False after the employee left the company.</param>
public sealed record EmployeeInfo(
    long UserId, string FullName, string? Email, string? JobTitle, long? DepartmentId, string? DepartmentName, string? DepartmentCode, bool IsLead,
    bool IsActive = true);

public sealed record DepartmentInfo(long Id, string Code, string Name, IReadOnlyList<long> LeadUserIds);

public sealed record EmployeeAvailability(EmployeeInfo Employee, IReadOnlyList<BusyPeriod> BusySlots)
{
    public bool IsBusy => BusySlots.Count > 0;
}

public sealed record BusyPeriod(DateTimeOffset From, DateTimeOffset To);

/// <summary>Department codes other modules rely on.</summary>
public static class DepartmentCodes
{
    /// <summary>Learning and development: may run orientation sessions (AC-UC-ONB-08).</summary>
    public const string LearningAndDevelopment = "LND";

    /// <summary>Confirms debts and advances when somebody leaves (AC-UC-OFB-06).</summary>
    public const string Accounting = "FIN";
    public const string InformationTechnology = "IT";
    public const string Administration = "ADM";
    public const string Security = "SEC";
    public const string CompensationAndBenefits = "CNB";
}
