using HRM.SharedKernel;

namespace HRM.Organization.Domain;

internal sealed class Department : Entity
{
    private Department() { }

    internal Department(long id, string code, string name)
    {
        Id = id;
        Code = code;
        Name = name;
    }

    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
}

/// <summary>An employee. <see cref="Entity.Id"/> is the HRM user id used in tokens and in every <c>*_by</c> column.</summary>
internal sealed class Employee : Entity
{
    private Employee() { }

    internal Employee(long userId, string fullName, string? email, string? jobTitle, long? departmentId, bool isLead)
    {
        Id = userId;
        FullName = fullName;
        Email = email;
        JobTitle = jobTitle;
        DepartmentId = departmentId;
        IsLead = isLead;
        IsActive = true;
    }

    public string FullName { get; private set; } = string.Empty;
    public string? Email { get; private set; }
    public string? JobTitle { get; private set; }
    public long? DepartmentId { get; private set; }
    public bool IsLead { get; private set; }
    public bool IsActive { get; private set; }

    internal void MarkLeft() => IsActive = false;
}

/// <summary>A busy period of an employee, synchronized from the calendar system.</summary>
internal sealed class BusySlot : Entity
{
    private BusySlot() { }

    internal BusySlot(long employeeId, DateTimeOffset startsAt, DateTimeOffset endsAt)
    {
        EmployeeId = employeeId;
        StartsAt = startsAt;
        EndsAt = endsAt;
    }

    public long EmployeeId { get; private set; }
    public DateTimeOffset StartsAt { get; private set; }
    public DateTimeOffset EndsAt { get; private set; }
}
