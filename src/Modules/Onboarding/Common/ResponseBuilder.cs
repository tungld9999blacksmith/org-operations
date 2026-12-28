using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Common;

/// <summary>Turns the process aggregate into API responses, with names and the tickets of the steps.</summary>
internal sealed class ResponseBuilder(NameBookFactory names, IExecutionTickets tickets, IClock clock, WorkSchedule schedule)
{
    public async Task<ProcessDetailResponse> ProcessAsync(OnboardingProcess process, CancellationToken cancellationToken) =>
        ProcessMapper.ToDetail(process, await names.ForAsync(process, cancellationToken),
            await TicketIdsAsync(process, cancellationToken), schedule, clock.UtcNow);

    public async Task<StepResponse> StepAsync(OnboardingProcess process, ProcessStep step, CancellationToken cancellationToken) =>
        ProcessMapper.ToStep(process, step, await names.ForAsync(process, cancellationToken),
            await TicketIdsAsync(process, cancellationToken), schedule, clock.UtcNow);

    public async Task<ProcessPersonResponse> PersonAsync(OnboardingProcess process, ProcessPerson person, CancellationToken cancellationToken) =>
        ProcessMapper.ToPerson(process, person, await names.ForAsync(process, cancellationToken));

    public async Task<IReadOnlyList<ProcessPersonResponse>> PeopleAsync(
        OnboardingProcess process, IReadOnlyList<ProcessPerson> people, CancellationToken cancellationToken)
    {
        var book = await names.ForAsync(process, cancellationToken);
        return people.Select(p => ProcessMapper.ToPerson(process, p, book)).ToList();
    }

    public async Task<PrepTaskResponse> PrepTaskAsync(OnboardingProcess process, PrepTask task, CancellationToken cancellationToken) =>
        ProcessMapper.ToPrepTask(task, await names.ForAsync(process, cancellationToken), schedule, clock.UtcNow);

    public async Task<OutcomeResponse> OutcomeAsync(OnboardingProcess process, long outcomeId, CancellationToken cancellationToken)
    {
        var (step, outcome) = process.FindOutcome(outcomeId)!.Value;
        return ProcessMapper.ToOutcome(process, step, outcome, await names.ForAsync(process, cancellationToken), schedule, clock.UtcNow);
    }

    /// <summary>Latest ticket of each step.</summary>
    private async Task<IReadOnlyDictionary<long, long>> TicketIdsAsync(OnboardingProcess process, CancellationToken cancellationToken) =>
        process.Steps.All(s => s.OwnerStatus == StepOwnerStatus.None)
            ? new Dictionary<long, long>()
            : (await tickets.ListByProcessAsync(StepTickets.Modules, process.Id, cancellationToken))
                .Where(t => t.SourceModule == StepTickets.StepModule)
                .GroupBy(t => t.SourceRef)
                .ToDictionary(g => g.Key, g => g.Max(t => t.Id));
}
