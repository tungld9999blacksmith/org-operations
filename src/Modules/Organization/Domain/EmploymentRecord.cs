using HRM.Organization.Interfaces;
using HRM.SharedKernel;

namespace HRM.Organization.Domain;

/// <summary>Employment data of one employee, synchronized from the HR system. <see cref="Entity.Id"/> is the employee id.</summary>
internal sealed class EmploymentRecord : Entity
{
    private EmploymentRecord() { }

    internal EmploymentRecord(
        long employeeId, ContractType contractType, long? managerId, decimal unusedLeaveDays, int trainingCommitments, decimal workedDays,
        DateOnly? timesheetThrough)
    {
        Id = employeeId;
        ContractType = contractType;
        ManagerId = managerId;
        UnusedLeaveDays = unusedLeaveDays;
        TrainingCommitments = trainingCommitments;
        WorkedDays = workedDays;
        TimesheetThrough = timesheetThrough;
    }

    public ContractType ContractType { get; private set; }
    public long? ManagerId { get; private set; }
    public decimal UnusedLeaveDays { get; private set; }
    public int TrainingCommitments { get; private set; }
    public decimal WorkedDays { get; private set; }
    public DateOnly? TimesheetThrough { get; private set; }
}
