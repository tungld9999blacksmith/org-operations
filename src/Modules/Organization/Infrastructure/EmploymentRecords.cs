using HRM.Organization.Domain;
using HRM.Organization.Interfaces;
using HRM.Platform.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HRM.Organization.Infrastructure;

internal sealed class EmploymentRecords(HrmDbContext db) : IEmploymentRecords
{
    public async Task<EmploymentInfo?> FindAsync(long employeeId, CancellationToken cancellationToken) =>
        (await GetAsync([employeeId], cancellationToken)).GetValueOrDefault(employeeId);

    public async Task<IReadOnlyDictionary<long, EmploymentInfo>> GetAsync(IEnumerable<long> employeeIds, CancellationToken cancellationToken)
    {
        var ids = employeeIds.Distinct().ToList();
        return await db.Set<EmploymentRecord>().AsNoTracking()
            .Where(e => ids.Contains(e.Id))
            .Select(e => new EmploymentInfo(
                e.Id, e.ContractType, e.ManagerId, e.UnusedLeaveDays, e.TrainingCommitments, e.WorkedDays, e.TimesheetThrough))
            .ToDictionaryAsync(e => e.EmployeeId, cancellationToken);
    }

    public async Task MarkLeftAsync(IReadOnlyCollection<long> employeeIds, CancellationToken cancellationToken)
    {
        foreach (var employee in await db.Set<Employee>().Where(e => employeeIds.Contains(e.Id)).ToListAsync(cancellationToken))
        {
            employee.MarkLeft();
        }
    }
}
