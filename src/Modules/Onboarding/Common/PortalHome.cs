using HRM.Onboarding.Interfaces;
using Microsoft.Extensions.Options;

namespace HRM.Onboarding.Common;

/// <summary>The home page of the new hire: only their own data, and nothing internal.</summary>
internal sealed class PortalHome(
    CaseItems caseItems, ICaseRecordRepository records, ResponseBuilder responses, StepTickets stepTickets, IOptions<OnboardingOptions> options,
    IClock clock, WorkSchedule schedule)
{
    public async Task<PortalHomeResponse> BuildAsync(CaseContext context, CancellationToken cancellationToken)
    {
        var (process, onboardingCase, person, _) = context;
        var now = clock.UtcNow;
        var items = await caseItems.ForAsync(process, onboardingCase, cancellationToken);
        var documents = await records.ListDocumentsAsync([onboardingCase.Id], cancellationToken);
        var acknowledged = (await records.ListAcknowledgementsAsync([onboardingCase.Id], cancellationToken))
            .ToDictionary(a => a.PolicyId, a => a.AcknowledgedAt);
        var steps = (await responses.ProcessAsync(process, cancellationToken)).Steps.Select(s => ForNewHire(s, person.Id)).ToList();
        var policyVersion = options.Value.ConsentPolicyVersion;

        return new PortalHomeResponse(
            NextStep(process, steps, now),
            items.Where(i => i.Holder.Role == CaseEvaluator.RoleNewHire).OrderBy(i => i.IsDone).ThenBy(i => i.DueAt).Select(i =>
                new PortalTodoResponse(SourceId(i.Code), i.Code, i.Title, i.IsDone, i.DueAt,
                    TimeStatusCalculator.Calculate(i.DueAt, i.CompletedAt, now, schedule.DueSoonWindow), i.CompletedAt)).ToList(),
            documents.Select(DocumentMapper.ForNewHire).ToList(),
            steps,
            onboardingCase.Id,
            new PortalConsentResponse(policyVersion, await records.HasConsentAsync(onboardingCase.Id, policyVersion, cancellationToken)),
            options.Value.Policies.Select(p =>
                new PortalPolicyResponse(p.Id, p.Title, p.Url, acknowledged.TryGetValue(p.Id, out var at) ? at : null)).ToList());
    }

    private PortalNextStepResponse NextStep(OnboardingProcess process, IReadOnlyList<StepResponse> steps, DateTimeOffset now)
    {
        if (steps.Where(s => s.DueAt > now).MinBy(s => s.DueAt) is not { } next)
        {
            return new PortalNextStepResponse(null, null, null, null, null);
        }

        var at = stepTickets.Slot(process, process.FindActiveStep(next.Id)!)?.From ?? next.DueAt;
        return new PortalNextStepResponse(at, next.Location, next.Owner,
            next.Phase == StepPhase.Day1 ? "The originals of your documents" : null, next.NewHireAction ?? next.Title);
    }

    /// <summary>Removes what concerns other new hires or the work of the departments.</summary>
    private static StepResponse ForNewHire(StepResponse step, long personId) => step with
    {
        DeclineReason = null,
        TicketId = null,
        DocumentIds = [],
        Variants = step.Variants.Where(v => v.PersonId == personId).ToList(),
        Outcomes = step.Outcomes.Where(o => o.AssigneeType == "NEW_HIRE")
            .Select(o => o with { Acknowledgements = o.Acknowledgements.Where(a => a.PersonId == personId).ToList() }).ToList(),
    };

    private static long? SourceId(string code) =>
        code.Split('-') is [("OUT" or "PREP" or "SESSION"), var number] && long.TryParse(number, out var id) ? id : null;
}
