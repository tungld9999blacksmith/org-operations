namespace HRM.Offboarding.Common;

/// <summary>Display names of the employees and departments that appear in one response.</summary>
internal sealed class NameBook(IReadOnlyDictionary<long, EmployeeInfo> employees, IReadOnlyDictionary<long, DepartmentInfo> departments)
{
    public string? Person(long? userId) => userId is { } id ? employees.GetValueOrDefault(id)?.FullName : null;

    public string? Department(long? departmentId) => departmentId is { } id ? departments.GetValueOrDefault(id)?.Name : null;

    public string? PersonOrDepartment(long? userId, long? departmentId) => userId is null ? Department(departmentId) : Person(userId);

    public ActorResponse? Actor(long? userId, string? role = null) => userId is { } id ? new ActorResponse(id, Person(id), role) : null;
}

internal sealed class NameBookFactory(IOrganizationDirectory directory)
{
    public async Task<NameBook> ForAsync(IEnumerable<long?> userIds, CancellationToken cancellationToken) => new(
        await directory.GetEmployeesAsync(userIds.OfType<long>(), cancellationToken),
        (await directory.ListDepartmentsAsync(cancellationToken)).ToDictionary(d => d.Id));

    public Task<NameBook> ForAsync(OffboardingProcess process, CancellationToken cancellationToken) => ForAsync([process], [], cancellationToken);

    public Task<NameBook> ForAsync(
        IReadOnlyCollection<OffboardingProcess> processes, IEnumerable<long?> extraUserIds, CancellationToken cancellationToken) =>
        ForAsync(processes.SelectMany(UserIds).Concat(extraUserIds), cancellationToken);

    private static IEnumerable<long?> UserIds(OffboardingProcess process) =>
        process.Leavers.SelectMany(l => new[] { l.ManagerId, l.EmployeeId })
            .Concat(process.Steps.Select(s => s.OwnerUserId))
            .Concat(process.Steps.SelectMany(s => s.Outcomes)
                .SelectMany(o => new[] { o.CompletedBy, o.AssigneeType == OutcomeAssigneeType.User ? o.AssigneeRef : null }))
            .Concat(process.PrepTasks.Select(t => t.AssigneeType == PrepAssigneeType.User ? t.AssigneeRef : null));
}
