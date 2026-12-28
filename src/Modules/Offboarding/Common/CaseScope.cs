namespace HRM.Offboarding.Common;

/// <summary>What the caller is in one case. Built once per request; every handler asks it instead of comparing IDs itself.</summary>
/// <param name="Self">The leaver, when the caller is one of the leavers of the case.</param>
/// <param name="TeamLeaverIds">Leavers the caller manages.</param>
/// <param name="ReceivesHandover">The caller received at least one handover item of the case.</param>
/// <param name="Department">Department of the caller, only for support and C&amp;B roles.</param>
/// <param name="IsDepartmentLead">The caller leads <paramref name="Department"/>.</param>
/// <param name="HasTicket">A ticket of the case is or was assigned to the caller.</param>
internal sealed record CaseViewer(
    long UserId, bool IsHr, bool IsCb, Leaver? Self, IReadOnlySet<long> TeamLeaverIds, bool ReceivesHandover, long? Department, bool IsDepartmentLead,
    bool HasTicket)
{
    public bool Manages(Leaver leaver) => TeamLeaverIds.Contains(leaver.Id);

    /// <summary>The assignee of the ticket, or the lead of the department (AC-UC-OFB-04, 05, 06).</summary>
    public bool WorksFor(long departmentId) => Department == departmentId && (IsDepartmentLead || HasTicket);

    public bool Participates(OffboardingProcess process) =>
        IsHr || IsCb || Self is not null || TeamLeaverIds.Count > 0 || ReceivesHandover || HasTicket
        || (IsDepartmentLead && process.ActiveSteps.Any(s => s.OwnerDepartmentId == Department))
        || process.ActiveSteps.SelectMany(s => s.Outcomes).Any(o => o.BelongsTo(UserId, Department))
        || process.PrepTasks.Any(t => (t.AssigneeType == PrepAssigneeType.User && t.AssigneeRef == UserId)
                                      || (t.AssigneeType == PrepAssigneeType.Dept && Department is not null && t.AssigneeRef == Department));

    /// <summary>
    /// Leavers never see internal data, whatever other role they have. A handover receiver sees it only with work of their own in this
    /// case: a support role alone is not enough.
    /// </summary>
    public bool SeesInternal =>
        Self is null && (IsHr || IsCb || TeamLeaverIds.Count > 0 || HasTicket || (Department is not null && !ReceivesHandover));

    public string RoleName => Self is not null ? OffboardingRoles.Leaver
        : IsHr ? OffboardingRoles.OfbHr
        : IsCb ? OffboardingRoles.CbStaff
        : TeamLeaverIds.Count > 0 ? OffboardingRoles.LineManager
        : IsDepartmentLead ? OffboardingRoles.SupportLead
        : Department is not null ? OffboardingRoles.SupportStaff
        : OffboardingRoles.HandoverReceiver;
}

internal sealed record LeaverContext(OffboardingProcess Process, Leaver Leaver, CaseViewer Viewer);

/// <summary>Loads a case and checks the role. A wrong role answers 403; a case the caller has no part in answers 404.</summary>
internal sealed class CaseScope(
    IOffboardingRepository processes, IRecordRepository records, IExecutionTickets tickets, IOrganizationDirectory directory, ICurrentUser user)
{
    private static readonly string[] SupportRoles = [OffboardingRoles.SupportStaff, OffboardingRoles.SupportLead, OffboardingRoles.CbStaff];

    public bool IsHr => user.IsInRole(OffboardingRoles.OfbHr);

    /// <summary>For operations of HR only.</summary>
    public async Task<Result<OffboardingProcess>> LoadForHrAsync(long processId, string action, CancellationToken cancellationToken)
    {
        if (!IsHr)
        {
            return Fail.Denied<OffboardingProcess>($"Only HR can {action}.");
        }

        return await processes.FindAsync(processId, cancellationToken) is { } process
            ? Result.Success(process)
            : Fail.NotFound<OffboardingProcess>("Case", processId);
    }

    public async Task<Result<(OffboardingProcess Process, CaseViewer Viewer)>> LoadAsync(
        long processId, string[] roles, CancellationToken cancellationToken)
    {
        if (!roles.Any(user.IsInRole))
        {
            return Fail.Denied<(OffboardingProcess, CaseViewer)>("Your role cannot do this.");
        }

        if (await processes.FindAsync(processId, cancellationToken) is not { } process)
        {
            return Fail.NotFound<(OffboardingProcess, CaseViewer)>("Case", processId);
        }

        var viewer = await ViewerAsync(process, cancellationToken);
        return viewer.IsHr || (process.IsPublished && viewer.Participates(process))
            ? Result.Success((process, viewer))
            : Fail.NotFound<(OffboardingProcess, CaseViewer)>("Case", processId);
    }

    /// <param name="allowed">Who may see this leaver. Everybody else gets 404.</param>
    public async Task<Result<LeaverContext>> LoadLeaverAsync(
        long leaverId, string[] roles, Func<CaseViewer, Leaver, bool> allowed, CancellationToken cancellationToken)
    {
        if (!roles.Any(user.IsInRole))
        {
            return Fail.Denied<LeaverContext>("Your role cannot do this.");
        }

        if (await processes.FindByLeaverAsync(leaverId, cancellationToken) is not { } process || process.FindLeaver(leaverId) is not { } leaver)
        {
            return Fail.NotFound<LeaverContext>("Leaver", leaverId);
        }

        var viewer = await ViewerAsync(process, cancellationToken);
        return allowed(viewer, leaver) && (viewer.IsHr || process.IsPublished)
            ? Result.Success(new LeaverContext(process, leaver, viewer))
            : Fail.NotFound<LeaverContext>("Leaver", leaverId);
    }

    public async Task<CaseViewer> ViewerAsync(OffboardingProcess process, CancellationToken cancellationToken)
    {
        var userId = user.UserId;
        var me = SupportRoles.Any(user.IsInRole) ? await directory.FindEmployeeAsync(userId, cancellationToken) : null;
        var leavers = process.CurrentLeavers.ToList();
        var receives = user.IsInRole(OffboardingRoles.HandoverReceiver)
                       && (await records.ListAsync<HandoverItem>(leavers.Select(l => l.Id).ToList(), cancellationToken))
                       .Any(i => i.ReceiverId == userId && i.Status != HandoverStatus.Draft);
        var hasTicket = me is not null
                        && (await tickets.ListByProcessAsync(StepTickets.Modules, process.Id, cancellationToken))
                        .Any(t => t.AssigneeId == userId && t.Status is not (TicketStatus.Pending or TicketStatus.Declined));
        return new CaseViewer(
            userId, IsHr, user.IsInRole(OffboardingRoles.CbStaff),
            user.IsInRole(OffboardingRoles.Leaver) ? leavers.FirstOrDefault(l => l.EmployeeId == userId) : null,
            user.IsInRole(OffboardingRoles.LineManager)
                ? leavers.Where(l => l.ManagerId == userId && l.EmployeeId != userId).Select(l => l.Id).ToHashSet()
                : new HashSet<long>(),
            receives, me?.DepartmentId, me?.IsLead == true && user.IsInRole(OffboardingRoles.SupportLead), hasTicket);
    }
}
