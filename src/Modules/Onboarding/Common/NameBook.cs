using HRM.Organization.Interfaces;
using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Common;

/// <summary>Display names of the employees, departments and new hires that appear in one response.</summary>
internal sealed class NameBook(
    IReadOnlyDictionary<long, EmployeeInfo> employees, IReadOnlyDictionary<long, DepartmentInfo> departments,
    IReadOnlyDictionary<long, string> newHires)
{
    public string? Person(long? userId) =>
        userId is { } id ? employees.GetValueOrDefault(id)?.FullName ?? newHires.GetValueOrDefault(id) : null;

    public string? Department(long? departmentId) => departmentId is { } id ? departments.GetValueOrDefault(id)?.Name : null;

    public string? PersonOrDepartment(long? userId, long? departmentId) => userId is null ? Department(departmentId) : Person(userId);

    public ActorResponse? Actor(long? userId, string? role = null) => userId is { } id ? new ActorResponse(id, Person(id), role) : null;

    public string? Holder(ItemHolder holder) => PersonOrDepartment(holder.UserId, holder.DepartmentId) ?? RoleName(holder.Role);

    private static string RoleName(string role) => role switch
    {
        CaseEvaluator.RoleHr => "HR Onboarding",
        CaseEvaluator.RoleHrAdmin => "HR Admin",
        CaseEvaluator.RoleManager => "Line manager",
        CaseEvaluator.RoleNewHire => "New hire",
        _ => "Not assigned",
    };
}

internal sealed class NameBookFactory(IOrganizationDirectory directory)
{
    public async Task<NameBook> ForAsync(IReadOnlyCollection<OnboardingProcess> processes, IEnumerable<long?> extraUserIds, CancellationToken cancellationToken)
    {
        var ids = processes.SelectMany(UserIds).Concat(extraUserIds).OfType<long>();
        var newHires = processes
            .SelectMany(p => p.Cases.Where(c => c.PortalUserId is not null).Select(c => (Id: c.PortalUserId!.Value, Name: p.PersonOf(c).FullName)))
            .ToDictionary(x => x.Id, x => x.Name);
        return new NameBook(
            await directory.GetEmployeesAsync(ids, cancellationToken),
            (await directory.ListDepartmentsAsync(cancellationToken)).ToDictionary(d => d.Id),
            newHires);
    }

    public Task<NameBook> ForAsync(OnboardingProcess process, CancellationToken cancellationToken) => ForAsync([process], [], cancellationToken);

    private static IEnumerable<long?> UserIds(OnboardingProcess process) =>
        process.People.Select(p => p.ManagerId)
            .Concat(process.Steps.Select(s => s.OwnerUserId))
            .Concat(process.Steps.SelectMany(s => s.Outcomes).SelectMany(o =>
                new[] { o.CompletedBy, o.AssigneeType == OutcomeAssigneeType.User ? o.AssigneeRef : null }))
            .Concat(process.PrepTasks.SelectMany(t =>
                new[] { t.DoneBy, t.AssigneeType == PrepAssigneeType.User && long.TryParse(t.AssigneeRef, out var id) ? id : null }));
}
