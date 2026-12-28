using HRM.Organization.Domain;
using HRM.Organization.Interfaces;
using HRM.Platform.Persistence;
using Microsoft.EntityFrameworkCore;

namespace HRM.Organization.Infrastructure;

internal sealed class OrganizationDirectory(HrmDbContext db) : IOrganizationDirectory
{
    public async Task<EmployeeInfo?> FindEmployeeAsync(long userId, CancellationToken cancellationToken) =>
        await Employees(db.Set<Employee>().Where(e => e.Id == userId)).FirstOrDefaultAsync(cancellationToken);

    public async Task<IReadOnlyDictionary<long, EmployeeInfo>> GetEmployeesAsync(IEnumerable<long> userIds, CancellationToken cancellationToken)
    {
        var ids = userIds.Distinct().ToList();
        return ids.Count == 0
            ? new Dictionary<long, EmployeeInfo>()
            : await Employees(db.Set<Employee>().Where(e => ids.Contains(e.Id))).ToDictionaryAsync(e => e.UserId, cancellationToken);
    }

    public async Task<IReadOnlyList<DepartmentInfo>> ListDepartmentsAsync(CancellationToken cancellationToken)
    {
        var departments = await db.Set<Department>().AsNoTracking().OrderBy(d => d.Name).ToListAsync(cancellationToken);
        var leads = await db.Set<Employee>().AsNoTracking()
            .Where(e => e.IsLead && e.IsActive && e.DepartmentId != null)
            .Select(e => new { e.Id, DepartmentId = e.DepartmentId!.Value })
            .ToListAsync(cancellationToken);
        var byDepartment = leads.ToLookup(l => l.DepartmentId, l => l.Id);
        return departments.Select(d => new DepartmentInfo(d.Id, d.Code, d.Name, byDepartment[d.Id].ToList())).ToList();
    }

    public async Task<IReadOnlyList<EmployeeAvailability>> GetAvailabilityAsync(
        DateTimeOffset from, DateTimeOffset to, long? departmentId, CancellationToken cancellationToken)
    {
        // timestamptz parameters must be UTC (Npgsql).
        var (start, end) = (from.ToUniversalTime(), to.ToUniversalTime());
        var employees = await Employees(db.Set<Employee>()
                .Where(e => e.IsActive && (departmentId == null || e.DepartmentId == departmentId))
                .OrderBy(e => e.FullName))
            .ToListAsync(cancellationToken);

        var slots = await db.Set<BusySlot>().AsNoTracking()
            .Where(b => b.StartsAt < end && b.EndsAt > start)
            .OrderBy(b => b.StartsAt)
            .ToListAsync(cancellationToken);
        var byEmployee = slots.ToLookup(b => b.EmployeeId, b => new BusyPeriod(b.StartsAt, b.EndsAt));

        return employees.Select(e => new EmployeeAvailability(e, byEmployee[e.UserId].ToList())).ToList();
    }

    private IQueryable<EmployeeInfo> Employees(IQueryable<Employee> source) =>
        from e in source.AsNoTracking()
        join d in db.Set<Department>().AsNoTracking() on e.DepartmentId equals (long?)d.Id into departments
        from d in departments.DefaultIfEmpty()
        select new EmployeeInfo(e.Id, e.FullName, e.Email, e.JobTitle, e.DepartmentId, d == null ? null : d.Name, d == null ? null : d.Code, e.IsLead,
            e.IsActive);
}
