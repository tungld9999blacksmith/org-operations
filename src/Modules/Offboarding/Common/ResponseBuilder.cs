namespace HRM.Offboarding.Common;

/// <summary>Builds the responses of case operations: resolves names and the tickets of the steps.</summary>
internal sealed class ResponseBuilder(NameBookFactory names, IExecutionTickets tickets, IClock clock, OffboardingSchedule schedule)
{
    public async Task<CaseDetailResponse> DetailAsync(OffboardingProcess process, CancellationToken cancellationToken) =>
        (await MapperAsync(process, cancellationToken)).Detail(await TicketIdsAsync(process, cancellationToken));

    public async Task<OffboardingStepResponse> StepAsync(OffboardingProcess process, OffboardingStep step, CancellationToken cancellationToken)
    {
        var ticketIds = await TicketIdsAsync(process, cancellationToken);
        return (await MapperAsync(process, cancellationToken)).ToStep(step, ticketIds.TryGetValue(step.Id, out var id) ? id : null);
    }

    public async Task<ProcessMapper> MapperAsync(OffboardingProcess process, CancellationToken cancellationToken) =>
        new(process, await names.ForAsync(process, cancellationToken), schedule, clock.UtcNow);

    public async Task<RecordMapper> RecordsAsync(IEnumerable<long?> userIds, CancellationToken cancellationToken) =>
        new(await names.ForAsync(userIds, cancellationToken), schedule, clock.UtcNow);

    /// <summary>Newest ticket of each step.</summary>
    public async Task<IReadOnlyDictionary<long, long>> TicketIdsAsync(OffboardingProcess process, CancellationToken cancellationToken) =>
        process.IsPublished
            ? (await tickets.ListByProcessAsync([StepTickets.StepModule], process.Id, cancellationToken))
                .GroupBy(t => t.SourceRef).ToDictionary(g => g.Key, g => g.Max(t => t.Id))
            : new Dictionary<long, long>();
}
