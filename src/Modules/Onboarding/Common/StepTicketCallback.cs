using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Common;

/// <summary>Keeps the step in line with its ticket. Runs in the transaction of the ticket handler.</summary>
internal sealed class StepTicketCallback(
    IProcessRepository processes, ICaseRecordRepository records, NameBookFactory names, IAuditLog audit, IClock clock, WorkSchedule schedule)
    : IStepTicketCallback
{
    public bool Handles(string sourceModule) => StepTickets.Modules.Contains(sourceModule);

    public string HrRole => OnboardingRoles.OnbHr;

    public string ProcessLink(long processId) => $"/onboarding/processes/{processId}";

    public async Task<IReadOnlyDictionary<long, IReadOnlyList<OutcomeResponse>>> GetOutcomesAsync(
        IReadOnlyCollection<long> sourceRefs, CancellationToken cancellationToken)
    {
        var found = await processes.ListByStepsAsync(sourceRefs, cancellationToken);
        var book = await names.ForAsync(found, [], cancellationToken);
        return found
            .SelectMany(p => p.Steps.Where(s => sourceRefs.Contains(s.Id)).Select(s => (Process: p, Step: s)))
            .ToDictionary(x => x.Step.Id, x => ToResponses(x.Process, x.Step, x.Step.Outcomes, book));
    }

    public async Task<IReadOnlyList<OutcomeResponse>> GetOpenOutcomesAsync(
        long sourceRef, long? assigneeId, long? departmentId, CancellationToken cancellationToken)
    {
        if (await processes.FindByStepAsync(sourceRef, cancellationToken) is not { } process || process.FindActiveStep(sourceRef) is not { } step)
        {
            return [];
        }

        var open = step.Outcomes.Where(o => !o.IsDone && o.BelongsTo(assigneeId, departmentId));
        return ToResponses(process, step, open, await names.ForAsync(process, cancellationToken));
    }

    public async Task OnChangedAsync(TicketChange change, CancellationToken cancellationToken)
    {
        if (change.SourceModule == StepTickets.RecoveryModule)
        {
            if (change is { Kind: TicketChangeKind.Completed, OtherOpenTickets: 0 }
                && await processes.FindByCaseAsync(change.SourceRef, cancellationToken) is { } cancelled)
            {
                cancelled.CompleteCancellation(change.SourceRef, change.ActorId, change.At);
                audit.Add("CASE_CANCELLED", "case", change.SourceRef);
            }

            return;
        }

        if (await processes.FindByStepAsync(change.SourceRef, cancellationToken) is not { } process)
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
                var author = (await names.ForAsync([process], [change.ActorId], cancellationToken)).Person(change.ActorId) ?? change.TicketCode;
                foreach (var onboardingCase in process.Cases.Where(c => c.IsActive))
                {
                    records.Add(new TrackMessage(onboardingCase.Id, MessageChannel.Internal, Limit($"{change.TicketCode}: {change.Note}"),
                        $"STEP-{change.SourceRef}", change.ActorId, author, "SUPPORT_STAFF", change.At));
                }

                break;
        }
    }

    private static string Limit(string text) => text.Length > TrackMessage.MaxLength ? text[..TrackMessage.MaxLength] : text;

    private IReadOnlyList<OutcomeResponse> ToResponses(
        OnboardingProcess process, ProcessStep step, IEnumerable<StepOutcome> outcomes, NameBook book) =>
        outcomes.OrderBy(o => o.SortOrder).Select(o => ProcessMapper.ToOutcome(process, step, o, book, schedule, clock.UtcNow)).ToList();
}
