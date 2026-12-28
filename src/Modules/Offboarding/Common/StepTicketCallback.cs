namespace HRM.Offboarding.Common;

/// <summary>Keeps the step in line with its ticket. Runs in the transaction of the ticket handler.</summary>
internal sealed class StepTicketCallback(
    IOffboardingRepository processes, IRecordRepository records, IOrganizationDirectory directory, NameBookFactory names, IClock clock,
    OffboardingSchedule schedule) : IStepTicketCallback
{
    public string HrRole => OffboardingRoles.OfbHr;
    public bool IssuesAssets => false;

    public bool Handles(string sourceModule) => StepTickets.Modules.Contains(sourceModule);

    public bool RefersToStep(string sourceModule) => sourceModule == StepTickets.StepModule;

    public string ProcessLink(long processId) => Links.Case(processId);

    public async Task<IReadOnlyDictionary<long, IReadOnlyList<OutcomeResponse>>> GetOutcomesAsync(
        IReadOnlyCollection<long> sourceRefs, CancellationToken cancellationToken)
    {
        var found = await processes.ListByStepsAsync(sourceRefs, cancellationToken);
        var book = await names.ForAsync(found, [], cancellationToken);
        var now = clock.UtcNow;
        return found
            .SelectMany(p => p.Steps.Where(s => sourceRefs.Contains(s.Id)).Select(s => (Mapper: new ProcessMapper(p, book, schedule, now), Step: s)))
            .ToDictionary(
                x => x.Step.Id,
                x => (IReadOnlyList<OutcomeResponse>)x.Step.Outcomes.OrderBy(o => o.SortOrder).Select(o => x.Mapper.ToTicketOutcome(x.Step, o)).ToList());
    }

    public async Task<IReadOnlyList<OutcomeResponse>> GetOpenOutcomesAsync(
        long sourceRef, long? assigneeId, long? departmentId, CancellationToken cancellationToken)
    {
        if (await processes.FindByStepAsync(sourceRef, cancellationToken) is not { } process || process.FindStep(sourceRef) is not { } step)
        {
            return [];
        }

        var mapper = new ProcessMapper(process, await names.ForAsync(process, cancellationToken), schedule, clock.UtcNow);
        return step.Outcomes.Where(o => !o.IsDone && o.BelongsTo(assigneeId, departmentId)).Select(o => mapper.ToTicketOutcome(step, o)).ToList();
    }

    /// <summary>A recovery, lock or clearance ticket closes only after its records are complete (BR-OFB-05, 06, 08).</summary>
    public async Task<IReadOnlyList<Error>> GetBlockersAsync(
        string sourceModule, long sourceRef, long? assigneeId, long? departmentId, CancellationToken cancellationToken)
    {
        if (sourceModule != StepTickets.StepModule
            || await processes.FindByStepAsync(sourceRef, cancellationToken) is not { } process
            || process.FindStep(sourceRef) is not { Purpose: not StepPurpose.General } step)
        {
            return [];
        }

        var department = departmentId
                         ?? (assigneeId is { } id ? (await directory.FindEmployeeAsync(id, cancellationToken))?.DepartmentId : null);
        var leaverIds = process.CurrentLeavers.Select(l => l.Id).ToList();
        return step.Purpose switch
        {
            StepPurpose.Recovery => (await records.ListAsync<ReturnItem>(leaverIds, cancellationToken))
                .Where(i => i.IsPending && i.DepartmentId == department)
                .Select(i => new Error(ErrorCodes.OutcomesOpen, $"Record the return of {i.AssetKind} {i.AssetCode} first.", $"returnItem:{i.Id}"))
                .ToList(),
            StepPurpose.AccountLock => (await records.ListAsync<AccessRevocation>(leaverIds, cancellationToken))
                .Where(a => a.DoneAt is null)
                .Select(a => new Error(ErrorCodes.OutcomesOpen, $"Confirm that the account \"{a.System}\" is locked first.", $"access:{a.Id}"))
                .ToList(),
            _ => (await records.ListAsync<Clearance>(leaverIds, cancellationToken))
                .Where(c => !c.IsAnswered && c.DepartmentId == department)
                .Select(c => new Error(ErrorCodes.OutcomesOpen, "Answer the clearance first.", $"clearance:{c.Id}"))
                .ToList(),
        };
    }

    public async Task OnChangedAsync(TicketChange change, CancellationToken cancellationToken)
    {
        if (change.SourceModule != StepTickets.StepModule || await processes.FindByStepAsync(change.SourceRef, cancellationToken) is not { } process)
        {
            return;
        }

        switch (change.Kind)
        {
            case TicketChangeKind.Accepted:
                process.MarkTicketAnswered(change.SourceRef, StepOwnerStatus.Accepted, null, change.ActorId, change.At);
                break;
            case TicketChangeKind.Dispatched:
                process.MarkTicketAnswered(change.SourceRef, StepOwnerStatus.DeptAssigned, null, change.ActorId, change.At);
                break;
            case TicketChangeKind.Declined:
                process.MarkTicketAnswered(change.SourceRef, StepOwnerStatus.Declined, change.Note, change.ActorId, change.At);
                break;
            case TicketChangeKind.Completed:
                process.MarkTicketDone(change.SourceRef, change.ActorId, change.At);
                break;
            case TicketChangeKind.Progress:
                var author = (await names.ForAsync([change.ActorId], cancellationToken)).Person(change.ActorId) ?? change.TicketCode;
                var text = $"{change.TicketCode}: {change.Note}";
                records.Add(new CaseMessage(process.Id, MessageChannel.Internal, text.Length > CaseMessage.MaxLength ? text[..CaseMessage.MaxLength] : text,
                    TaskCodes.Step(change.SourceRef), change.ActorId, author, OffboardingRoles.SupportStaff, change.At));
                break;
        }
    }
}
