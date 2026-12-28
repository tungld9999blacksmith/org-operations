using HRM.Notifications.Interfaces;

namespace HRM.Offboarding.Common;

/// <summary>Notifications that several operations send. In-app only.</summary>
internal sealed class CaseNotices(INotifier notifier, Departments departments)
{
    public void ToLeavers(OffboardingProcess process, string kind, string title)
    {
        foreach (var leaver in process.CurrentLeavers)
        {
            notifier.ToUser(leaver.EmployeeId, kind, title, Links.LeaverHome);
        }
    }

    public void ToManagers(OffboardingProcess process, string kind, string title)
    {
        foreach (var managerId in process.CurrentLeavers.Select(l => l.ManagerId).OfType<long>().Distinct())
        {
            notifier.ToUser(managerId, kind, title, Links.Case(process.Id));
        }
    }

    public void ToHr(string kind, string title, string link) => notifier.ToRole(OffboardingRoles.OfbHr, kind, title, link);

    /// <returns>False when the department does not exist or has no lead.</returns>
    public async Task<bool> ToDepartmentAsync(string code, string kind, string title, string link, CancellationToken cancellationToken) =>
        ToLeads(await departments.FindAsync(code, cancellationToken), kind, title, link);

    public async Task<bool> ToDepartmentAsync(long id, string kind, string title, string link, CancellationToken cancellationToken) =>
        ToLeads(await departments.FindAsync(id, cancellationToken), kind, title, link);

    private bool ToLeads(DepartmentInfo? department, string kind, string title, string link)
    {
        foreach (var leadId in department?.LeadUserIds ?? [])
        {
            notifier.ToUser(leadId, kind, title, link);
        }

        return department?.LeadUserIds.Count > 0;
    }
}
