namespace HRM.Onboarding.Common;

/// <summary>Builds the response of <c>getCase</c> for the person who asks.</summary>
internal sealed class CaseDetails(
    CaseItems caseItems, ICaseRecordRepository records, NameBookFactory names, CaseAccess access, ICurrentUser user, IClock clock,
    WorkSchedule schedule)
{
    public async Task<CaseDetailResponse> BuildAsync(CaseContext context, CancellationToken cancellationToken)
    {
        var (process, onboardingCase, person, _) = context;
        var all = await caseItems.ForAsync(process, onboardingCase, cancellationToken);
        var visible = await VisibleAsync(context, all, cancellationToken);
        var book = await names.ForAsync(process, cancellationToken);
        var pinned = await records.ListPinnedAsync(onboardingCase.Id, context.VisibleChannels, cancellationToken);
        var now = clock.UtcNow;

        var items = visible.Select(i => new CaseItemResponse(i.Code, i.Title, ApiNames.ToApiName(i.Phase), book.Holder(i.Holder),
            i.IsDone ? "DONE" : "OPEN", i.DueAt, TimeStatusCalculator.Calculate(i.DueAt, i.CompletedAt, now, schedule.DueSoonWindow),
            i.CompletedAt)).ToList();
        return new CaseDetailResponse(
            onboardingCase.Id,
            onboardingCase.StatusAt(CaseEvaluator.IsReady(all), schedule.LocalDate(now) >= process.StartDate),
            ProcessMapper.ToPerson(process, person, book),
            process.Id,
            process.StartDate,
            items.GroupBy(i => i.Phase).Select(g => new CasePhaseResponse(
                g.Key, g.Count(i => i.Status == "DONE"), g.Count(), g.Count(i => i.TimeStatus == TimeStatus.Overdue))).ToList(),
            items,
            pinned.Select(m => m.Text).ToList(),
            onboardingCase.ProbationEndDate,
            onboardingCase.ProbationReviewDate);
    }

    /// <summary>A new hire sees their own part, support staff what is assigned to them or their department.</summary>
    private async Task<IReadOnlyList<CaseItem>> VisibleAsync(CaseContext context, IReadOnlyList<CaseItem> items, CancellationToken cancellationToken)
    {
        if (context.IsNewHire)
        {
            return items.Where(i => i.Holder.Role == CaseEvaluator.RoleNewHire).ToList();
        }

        if (OnboardingAccess.CanView(user) || user.IsInRole(OnboardingRoles.LineManager) || user.IsInRole(OnboardingRoles.Buddy))
        {
            return items;
        }

        var departmentId = await access.MyDepartmentAsync(cancellationToken);
        return items.Where(i => i.Holder.UserId == user.UserId || (departmentId is not null && i.Holder.DepartmentId == departmentId)).ToList();
    }
}
