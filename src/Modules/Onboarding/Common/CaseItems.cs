using HRM.Onboarding.Interfaces;
using Microsoft.Extensions.Options;

namespace HRM.Onboarding.Common;

/// <summary>Loads what the evaluator needs and builds the checklist of each case.</summary>
internal sealed class CaseItems(ICaseRecordRepository records, IOptions<OnboardingOptions> options, WorkSchedule schedule)
{
    public async Task<IReadOnlyList<CaseItem>> ForAsync(
        OnboardingProcess process, OnboardingCase onboardingCase, CancellationToken cancellationToken) =>
        (await ForAsync([process], [onboardingCase], cancellationToken))[onboardingCase.Id];

    /// <returns>Checklist by case ID.</returns>
    public async Task<IReadOnlyDictionary<long, IReadOnlyList<CaseItem>>> ForAsync(
        IReadOnlyCollection<OnboardingProcess> processes, IReadOnlyCollection<OnboardingCase> cases, CancellationToken cancellationToken)
    {
        var ids = cases.Select(c => c.Id).ToList();
        var processById = processes.ToDictionary(p => p.Id);
        var documents = (await records.ListDocumentsAsync(ids, cancellationToken)).ToLookup(d => d.CaseId);
        var acknowledgements = (await records.ListAcknowledgementsAsync(ids, cancellationToken)).ToLookup(a => a.CaseId);
        var plans = (await records.ListPlansAsync(ids, cancellationToken)).ToDictionary(p => p.CaseId);
        var mails = await records.WelcomeMailDatesAsync(ids, cancellationToken);
        var sessions = await records.ListSessionsAsync(ids, cancellationToken);
        var policyIds = options.Value.Policies.Select(p => p.Id).ToHashSet();

        return cases.ToDictionary(c => c.Id, c => CaseEvaluator.Items(processById[c.ProcessId], c, new CaseFacts(
            documents[c.Id].ToList(),
            mails.TryGetValue(c.Id, out var mailAt) ? mailAt : null,
            plans.GetValueOrDefault(c.Id),
            policyIds.Count,
            acknowledgements[c.Id].Where(a => policyIds.Contains(a.PolicyId)).ToList(),
            sessions.Where(s => s.Attendees.Any(a => a.CaseId == c.Id)).ToList()), schedule));
    }
}
