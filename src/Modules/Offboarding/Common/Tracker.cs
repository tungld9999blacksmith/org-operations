namespace HRM.Offboarding.Common;

internal enum TrackerStatus
{
    NotStarted,
    InProgress,
    Waiting,
    Done,
    Outstanding,
    Na,
}

internal enum TrackerKind
{
    Step,
    Prep,
    Handover,
    HandoverConfirm,
    Return,
    Access,
    Clearance,
    ExitInterview,
    Settlement,
    Document,
    Close,
}

internal static class TaskCodes
{
    public static string Step(long id) => $"STEP-{id}";
    public static string Prep(long id) => $"PREP-{id}";
}

/// <summary>One task of the tracker before the privacy filter.</summary>
/// <param name="LeaverId">The leaver the task is about; null when it is about the whole case.</param>
/// <param name="OwnerRole">Role that holds the task when it is not one person or department.</param>
internal sealed record TrackerItem(
    TrackerKind Kind, string Code, int Phase, string Title, string OwnerName, long? LeaverId, long? OwnerUserId, long? OwnerDepartmentId,
    string? OwnerRole, TrackerStatus Status, int Percent, string? Result, DateTimeOffset DueAt, DateTimeOffset? CompletedAt);

/// <summary>
/// Who sees which task (AC-UC-OFB-13, privacy policy in api/README.md). Pure, so that every role is covered by a unit test.
/// </summary>
internal static class TrackerPrivacy
{
    public const string BehindSchedule = "Behind schedule";

    public static bool CanSee(CaseViewer viewer, TrackerItem item)
    {
        // Somebody who leaves sees the leaver view only, whatever other role they have.
        if (viewer.Self is { } self)
        {
            return item.Kind switch
            {
                TrackerKind.Step => true,
                TrackerKind.Prep => item.OwnerRole == OffboardingRoles.Leaver,
                TrackerKind.Handover or TrackerKind.HandoverConfirm or TrackerKind.Return or TrackerKind.Document => item.LeaverId == self.Id,
                _ => false,
            };
        }

        if (viewer.IsHr)
        {
            return true;
        }

        return (viewer.IsCb && item.Kind != TrackerKind.ExitInterview)
               || (viewer.TeamLeaverIds.Count > 0 && ManagerSees(viewer, item))
               || (viewer.ReceivesHandover && item.Kind == TrackerKind.Handover && item.OwnerUserId == viewer.UserId)
               || SupportSees(viewer, item);
    }

    /// <summary>The caller holds the task, so they may post progress on it.</summary>
    public static bool Owns(CaseViewer viewer, TrackerItem item) =>
        item.OwnerUserId is not null ? item.OwnerUserId == viewer.UserId
        : item.OwnerDepartmentId is { } departmentId ? viewer.WorksFor(departmentId)
        : item.OwnerRole switch
        {
            OffboardingRoles.Leaver => viewer.Self is not null,
            OffboardingRoles.LineManager => viewer.TeamLeaverIds.Count > 0 && (item.LeaverId is null || viewer.TeamLeaverIds.Contains(item.LeaverId.Value)),
            OffboardingRoles.CbStaff => viewer.IsCb,
            OffboardingRoles.OfbHr => viewer.IsHr && viewer.Self is null,
            _ => false,
        };

    /// <summary>What was written as the result is for the owner and HR. A leaver and a manager see only that work of others is done.</summary>
    public static string? Result(CaseViewer viewer, TrackerItem item)
    {
        var isPrivate = viewer.Self is not null || (item.Phase == TrackerBuilder.ClearancePhase && !viewer.IsHr && !viewer.IsCb);
        return isPrivate && !Owns(viewer, item) ? null : item.Result;
    }

    /// <summary>A leaver sees neutral words for work of others that is late.</summary>
    public static string? DisplayLabel(CaseViewer viewer, TrackerItem item, TimeStatus status) =>
        viewer.Self is not null && status == TimeStatus.Overdue && !Owns(viewer, item) ? BehindSchedule : null;

    private static bool ManagerSees(CaseViewer viewer, TrackerItem item) => item.Kind switch
    {
        TrackerKind.Step => true,
        TrackerKind.Prep => item.OwnerRole is OffboardingRoles.LineManager or OffboardingRoles.Leaver || item.OwnerUserId == viewer.UserId,
        TrackerKind.Handover or TrackerKind.HandoverConfirm or TrackerKind.Return or TrackerKind.Access =>
            item.LeaverId is { } leaverId && viewer.TeamLeaverIds.Contains(leaverId),
        _ => false,
    };

    private static bool SupportSees(CaseViewer viewer, TrackerItem item) =>
        item.Kind is TrackerKind.Step or TrackerKind.Prep or TrackerKind.Return or TrackerKind.Access or TrackerKind.Clearance
        && (item.OwnerUserId == viewer.UserId || (item.OwnerDepartmentId is { } departmentId && viewer.WorksFor(departmentId)));
}

/// <summary>Collects the tasks of every party in one list (FEAT-OFB-001, US-OFB-20).</summary>
internal sealed class TrackerBuilder(
    IRecordRepository records, NameBookFactory names, Departments departments, IClock clock, OffboardingSchedule schedule)
{
    public static readonly string[] Phases =
    [
        "Setup", "Work handover", "Clearance, exit interview", "Last working day", "Final settlement, documents", "Close case",
    ];

    /// <summary>Index in <see cref="Phases"/>.</summary>
    public const int ClearancePhase = 2;

    private const string HrName = "HR";

    public async Task<IReadOnlyList<TrackerItem>> BuildAsync(OffboardingProcess process, CancellationToken cancellationToken)
    {
        var leavers = process.CurrentLeavers.OrderBy(l => l.Id).ToList();
        var ids = leavers.Select(l => l.Id).ToList();
        var handover = await records.ListAsync<HandoverItem>(ids, cancellationToken);
        var returns = await records.ListAsync<ReturnItem>(ids, cancellationToken);
        var access = await records.ListAsync<AccessRevocation>(ids, cancellationToken);
        var clearances = await records.ListAsync<Clearance>(ids, cancellationToken);
        var interviews = (await records.ListAsync<ExitInterview>(ids, cancellationToken)).ToDictionary(e => e.LeaverId);
        var settlements = (await records.ListAsync<SettlementInput>(ids, cancellationToken)).ToDictionary(s => s.LeaverId);
        var documents = await records.ListAsync<OffboardingDocument>(ids, cancellationToken);
        var progress = await records.LatestProgressAsync(process.Id, cancellationToken);
        var book = await names.ForAsync([process], handover.Select(h => (long?)h.ReceiverId), cancellationToken);
        var itDepartment = await departments.FindAsync(DepartmentCodes.InformationTechnology, cancellationToken);
        var mapper = new ProcessMapper(process, book, schedule, clock.UtcNow);
        var items = new List<TrackerItem>();

        foreach (var task in process.PrepTasks.OrderBy(t => t.DueAt).ThenBy(t => t.Id))
        {
            var code = TaskCodes.Prep(task.Id);
            var posted = progress.GetValueOrDefault(code);
            items.Add(new TrackerItem(TrackerKind.Prep, code, 0, task.Text, mapper.Assignee(task) ?? HrName, null,
                task.AssigneeType == PrepAssigneeType.User ? task.AssigneeRef : null,
                task.AssigneeType == PrepAssigneeType.Dept ? task.AssigneeRef : null,
                RoleOf(task.AssigneeType),
                task.NotApplicableReason is not null ? TrackerStatus.Na : Status(task.IsDone, posted), Percent(task.IsDone, posted),
                task.NotApplicableReason ?? posted?.Result, task.DueAt, task.DoneAt));
        }

        foreach (var step in process.ActiveSteps.Where(s => s.IsTracked))
        {
            var code = TaskCodes.Step(step.Id);
            var posted = progress.GetValueOrDefault(code);
            var done = step.CompletedAt is not null;
            var status = done ? TrackerStatus.Done
                : step.OwnerStatus is StepOwnerStatus.Sent or StepOwnerStatus.Pending ? TrackerStatus.Waiting
                : step.OwnerStatus == StepOwnerStatus.Declined ? TrackerStatus.Outstanding
                : step.Outcomes.Any(o => o.IsDone) || step.OwnerStatus != StepOwnerStatus.None ? TrackerStatus.InProgress
                : Status(false, posted);
            var share = step.Outcomes.Count == 0 ? 0 : 100 * step.Outcomes.Count(o => o.IsDone) / step.Outcomes.Count;
            var results = step.Outcomes.Select(o => o.ResultText).OfType<string>().ToList();
            var leaverOnly = !step.HasOwner && step.Outcomes.Count > 0 && step.Outcomes.All(o => o.AssigneeType == OutcomeAssigneeType.Leaver);
            items.Add(new TrackerItem(TrackerKind.Step, code, PhaseOf(step), step.Title,
                book.PersonOrDepartment(step.OwnerUserId, step.OwnerDepartmentId) ?? (leaverOnly ? "Leaver" : HrName), null, step.OwnerUserId,
                step.OwnerDepartmentId, step.HasOwner ? null : leaverOnly ? OffboardingRoles.Leaver : OffboardingRoles.OfbHr, status,
                done ? 100 : Math.Max(share, posted?.Percent ?? 0), results.Count > 0 ? string.Join("; ", results) : posted?.Result, step.DueAt,
                step.CompletedAt));
        }

        foreach (var leaver in leavers)
        {
            var suffix = leavers.Count > 1 ? $" · {leaver.FullName}" : string.Empty;
            foreach (var item in handover.Where(h => h.LeaverId == leaver.Id))
            {
                var status = item.Status switch
                {
                    HandoverStatus.Accepted => TrackerStatus.Done,
                    HandoverStatus.Sent => TrackerStatus.Waiting,
                    HandoverStatus.Draft => TrackerStatus.NotStarted,
                    _ => TrackerStatus.InProgress,
                };

                // The receiver holds a sent item; before and after that the leaver does.
                var withReceiver = item.Status is HandoverStatus.Sent or HandoverStatus.Accepted;
                items.Add(new TrackerItem(TrackerKind.Handover, $"HO-{item.Id}", 1, item.Title + suffix,
                    withReceiver ? book.Person(item.ReceiverId) ?? "Receiver" : leaver.FullName, leaver.Id,
                    withReceiver ? item.ReceiverId : leaver.EmployeeId, null, null, status, status == TrackerStatus.Done ? 100 : 0, null, item.DueAt,
                    item.CompletedAt));
            }

            var confirmed = leaver.HandoverConfirmedAt;
            Add(TrackerKind.HandoverConfirm, $"HOC-{leaver.Id}", 1, $"Confirm that the handover is complete{suffix}",
                book.Person(leaver.ManagerId) ?? "Line manager", leaver.Id, null, OffboardingRoles.LineManager, confirmed is not null,
                schedule.Due(process.LastWorkingDay, -1), confirmed);

            foreach (var clearance in clearances.Where(c => c.LeaverId == leaver.Id))
            {
                var name = book.Department(clearance.DepartmentId) ?? "Department";
                items.Add(new TrackerItem(TrackerKind.Clearance, $"CLR-{clearance.Id}", 2, $"Clearance of {name}{suffix}", name, leaver.Id, null,
                    clearance.DepartmentId, null, clearance.Status switch
                    {
                        ClearanceStatus.NoneOutstanding => TrackerStatus.Done,
                        ClearanceStatus.Pending => TrackerStatus.Waiting,
                        _ => TrackerStatus.Outstanding,
                    }, clearance.IsAnswered ? 100 : 0, null, clearance.DueAt, clearance.RespondedAt));
            }

            var interview = interviews.GetValueOrDefault(leaver.Id);
            items.Add(new TrackerItem(TrackerKind.ExitInterview, $"EXIT-{leaver.Id}", 2, $"Exit interview{suffix}", HrName, leaver.Id, null, null,
                OffboardingRoles.OfbHr,
                interview is null ? TrackerStatus.NotStarted : interview.Result == ExitInterviewResult.Declined ? TrackerStatus.Na : TrackerStatus.Done,
                interview is null ? 0 : 100, null, schedule.Due(process.LastWorkingDay, -3), interview?.RecordedAt));

            foreach (var item in returns.Where(r => r.LeaverId == leaver.Id))
            {
                var missing = item.Condition == ReturnCondition.Missing;
                items.Add(new TrackerItem(TrackerKind.Return, $"RET-{item.Id}", 3, $"Return {item.AssetKind} {item.AssetCode}{suffix}",
                    book.Department(item.DepartmentId) ?? "Department", leaver.Id, null, item.DepartmentId, null,
                    missing ? TrackerStatus.Outstanding : item.IsPending ? TrackerStatus.NotStarted : TrackerStatus.Done, item.IsPending ? 0 : 100,
                    item.Condition is { } condition ? ApiNames.Of(condition) : null, item.DueAt, item.ReceivedAt));
            }

            foreach (var account in access.Where(a => a.LeaverId == leaver.Id))
            {
                items.Add(new TrackerItem(TrackerKind.Access, $"ACC-{account.Id}", 3, $"Lock {account.System}{suffix}", itDepartment?.Name ?? "IT",
                    leaver.Id, null, itDepartment?.Id, null, Status(account.DoneAt is not null, null), account.DoneAt is null ? 0 : 100, null,
                    account.ScheduledAt, account.DoneAt));
            }

            var settlement = settlements.GetValueOrDefault(leaver.Id);
            Add(TrackerKind.Settlement, $"SET-{leaver.Id}", 4, $"Send the settlement input to Payroll{suffix}", "C&B", leaver.Id, null,
                OffboardingRoles.CbStaff, settlement is not null, schedule.At(process.PaymentDueDate), settlement?.SentAt);

            foreach (var type in OffboardingDocument.Mandatory)
            {
                var issued = documents.Where(d => d.LeaverId == leaver.Id && d.DocType == type).MinBy(d => d.IssuedAt ?? DateTimeOffset.MaxValue)?.IssuedAt;
                Add(TrackerKind.Document, $"DOC-{leaver.Id}-{(type == OffboardingDocType.TerminationDecision ? 1 : 2)}", 4,
                    (type == OffboardingDocType.TerminationDecision ? "Issue the termination decision" : "Issue the handover minutes") + suffix, HrName,
                    leaver.Id, null, OffboardingRoles.OfbHr, issued is not null, schedule.Due(process.LastWorkingDay, 0), issued);
            }
        }

        Add(TrackerKind.Close, "CLOSE", 5, "Close the case", HrName, null, null, OffboardingRoles.OfbHr, process.ClosedAt is not null,
            schedule.At(process.PaymentDueDate), process.ClosedAt);
        return items;

        void Add(TrackerKind kind, string code, int phase, string title, string owner, long? leaverId, long? userId, string role, bool done,
            DateTimeOffset dueAt, DateTimeOffset? completedAt) =>
            items.Add(new TrackerItem(kind, code, phase, title, owner, leaverId, userId, null, role, Status(done, null), done ? 100 : 0, null, dueAt,
                completedAt));
    }

    public TrackerTaskResponse ToResponse(CaseViewer viewer, TrackerItem item)
    {
        var timeStatus = schedule.StatusOf(item.DueAt, item.CompletedAt, clock.UtcNow);
        return new TrackerTaskResponse(item.Code, item.Title, item.OwnerName, item.Status, item.Percent, TrackerPrivacy.Result(viewer, item),
            TrackerPrivacy.DisplayLabel(viewer, item, timeStatus), item.DueAt, timeStatus, item.CompletedAt);
    }

    private static int PhaseOf(OffboardingStep step) => step switch
    {
        { Purpose: StepPurpose.Clearance } => ClearancePhase,
        { Phase: OffboardingPhase.BeforeLwd } => 0,
        { Phase: OffboardingPhase.Lwd } => 3,
        _ => 4,
    };

    private static string? RoleOf(PrepAssigneeType type) => type switch
    {
        PrepAssigneeType.Hr => OffboardingRoles.OfbHr,
        PrepAssigneeType.Manager => OffboardingRoles.LineManager,
        PrepAssigneeType.Leaver => OffboardingRoles.Leaver,
        _ => null,
    };

    private static TrackerStatus Status(bool done, TaskProgressEntry? posted) =>
        done ? TrackerStatus.Done : posted is { Percent: > 0 } ? TrackerStatus.InProgress : TrackerStatus.NotStarted;

    private static int Percent(bool done, TaskProgressEntry? posted) => done ? 100 : posted?.Percent ?? 0;
}
