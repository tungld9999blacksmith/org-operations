namespace HRM.Onboarding.Domain.Cases;

/// <summary>Who has to act: a user, a department, or a role when nobody is named.</summary>
internal sealed record ItemHolder(string Role, long? UserId = null, long? DepartmentId = null);

/// <summary>One line on the checklist of a case.</summary>
/// <param name="DayOne">Must be done for "Ready for day 1" (BR-ONB-06).</param>
/// <param name="Mandatory">Must be done to close the case (BR-ONB-14).</param>
internal sealed record CaseItem(
    string Code, string Title, StepPhase Phase, ItemHolder Holder, DateTimeOffset DueAt, DateTimeOffset? CompletedAt, bool DayOne,
    bool Mandatory = true)
{
    public bool IsDone => CompletedAt is not null;
}

/// <summary>Everything outside the process aggregate that decides the state of a case.</summary>
internal sealed record CaseFacts(
    IReadOnlyList<OnboardingDocument> Documents,
    DateTimeOffset? WelcomeMailAt,
    IntegrationPlan? Plan,
    int PolicyCount,
    IReadOnlyList<PolicyAcknowledgement> Acknowledgements,
    IReadOnlyList<OnboardingSession> Sessions);

/// <summary>
/// Builds the checklist of a case from the data. Codes and deadlines of the fixed items come from
/// <c>onboarding/02-checklist-catalog.md</c>. Pure: no I/O and no clock.
/// </summary>
internal static class CaseEvaluator
{
    public const string RoleHr = "ONB_HR";
    public const string RoleHrAdmin = "ONB_HR_ADMIN";
    public const string RoleManager = "LINE_MANAGER";
    public const string RoleNewHire = "NEW_HIRE";

    public static IReadOnlyList<CaseItem> Items(OnboardingProcess process, OnboardingCase onboardingCase, CaseFacts facts, WorkSchedule schedule)
    {
        var person = process.PersonOf(onboardingCase);
        var newHire = new ItemHolder(RoleNewHire, onboardingCase.PortalUserId);
        var manager = new ItemHolder(RoleManager, person.ManagerId);
        DateTimeOffset Due(int offset) => DueDateCalculator.For(process.StartDate, offset, null, schedule);

        var items = new List<CaseItem>();
        foreach (var step in process.ActiveSteps.Where(s => s.IsTracked))
        {
            items.Add(new CaseItem($"STEP-{step.Id}", step.Title, step.Phase,
                step.HasOwner ? new ItemHolder("OWNER", step.OwnerUserId, step.OwnerDepartmentId) : new ItemHolder(RoleHr),
                step.DueAt, step.CompletedAt, DayOne: step.Phase == StepPhase.Before));

            // What this person has to confirm is their own item, even while others have not confirmed yet.
            items.AddRange(step.Outcomes.Where(o => o.AssigneeType == OutcomeAssigneeType.NewHire).Select(o => new CaseItem(
                $"OUT-{o.Id}", o.Text, step.Phase, newHire, step.DueAt,
                o.Acknowledgements.FirstOrDefault(a => a.ProcessPersonId == person.Id)?.AcknowledgedAt ?? o.CompletedAt,
                DayOne: step.Phase == StepPhase.Before)));
        }

        foreach (var task in process.PrepTasks)
        {
            var dayOne = task.DueAt is { } due && schedule.LocalDate(due) < process.StartDate;
            items.Add(new CaseItem($"PREP-{task.Id}", task.Text, StepPhase.Before, HolderOf(task, newHire),
                task.DueAt ?? Due(0), task.DoneAt, dayOne));
        }

        var documents = facts.Documents;
        var mandatory = DocumentCatalog.Mandatory
            .Select(type => (Type: type, Document: documents.FirstOrDefault(d => d.DocType == type.Code))).ToList();
        items.Add(new CaseItem("HR-02", "Send the welcome mail", StepPhase.Before, new ItemHolder(RoleHr), Due(-7), facts.WelcomeMailAt, DayOne: true));
        items.Add(new CaseItem("QL-01", "Choose a buddy", StepPhase.Before, manager, Due(-5), facts.Plan?.BuddySetAt, DayOne: true));
        items.Add(new CaseItem("QL-03", "Write the integration plan", StepPhase.Before, manager, Due(-1), facts.Plan?.GoalsSetAt, DayOne: true));
        items.Add(new CaseItem("NV-02", "Submit the personal documents", StepPhase.Before, newHire, Due(-3),
            LatestWhenAll(mandatory, d => d?.Status is DocumentStatus.Deferred ? d.CreatedAt : d?.SubmittedAt), DayOne: true));
        items.Add(new CaseItem("AD-01", "Review and accept the documents", StepPhase.Before, new ItemHolder(RoleHrAdmin), Due(-2),
            LatestWhenAll(mandatory, d => d?.Status is DocumentStatus.Deferred ? d.CreatedAt : d?.AcceptedAt), DayOne: true));
        items.Add(new CaseItem("NV-11", "Supply the deferred documents", StepPhase.Week1, newHire,
            documents.Where(d => d.Status == DocumentStatus.Deferred).Min(d => d.SupplementDue) is { } supplementDue
                ? WorkingDays.ToUtc(supplementDue, schedule.DefaultDeadline, schedule.Zone) : Due(0),
            LatestWhenAll(mandatory, d => d?.AcceptedAt), DayOne: false));
        items.Add(new CaseItem("AD-02", "Verify the originals and return them", StepPhase.Day1, new ItemHolder(RoleHrAdmin), Due(0),
            LatestWhenAll(mandatory.Where(m => m.Type.CheckOriginal).ToList(), d => d?.OriginalVerifiedAt), DayOne: false));

        if (facts.PolicyCount > 0)
        {
            items.Add(new CaseItem("NV-06", "Read and confirm the policies", StepPhase.Week1, newHire, Due(3),
                facts.Acknowledgements.Count >= facts.PolicyCount ? facts.Acknowledgements.Max(a => a.AcknowledgedAt) : null, DayOne: false));
        }

        items.AddRange(facts.Sessions.Select(s => new CaseItem($"SESSION-{s.Id}", s.Title,
            schedule.LocalDate(s.StartAt) == process.StartDate ? StepPhase.Day1 : StepPhase.Week1, newHire, s.EndAt,
            s.Attendees.FirstOrDefault(a => a.CaseId == onboardingCase.Id)?.PassedAt, DayOne: false)));
        return items;
    }

    public static bool IsReady(IEnumerable<CaseItem> items) => items.Where(i => i.DayOne).All(i => i.IsDone);

    /// <summary>What still blocks closing (BR-ONB-14); empty when the case can close.</summary>
    public static IReadOnlyList<Error> CloseViolations(IEnumerable<CaseItem> items, DateOnly startDate, DateOnly today)
    {
        var violations = items.Where(i => i is { Mandatory: true, IsDone: false })
            .Select(i => new Error("BR-ONB-14", $"\"{i.Title}\" is not done.", $"item:{i.Code}")).ToList();
        if (today < startDate)
        {
            violations.Insert(0, new Error("BR-ONB-14", "The new hire has not started yet.", "startDate"));
        }

        return violations;
    }

    public static ItemHolder HolderOf(PrepTask task, ItemHolder newHire) => task.AssigneeType switch
    {
        PrepAssigneeType.User => new ItemHolder("USER", UserId: Reference(task)),
        PrepAssigneeType.Dept => new ItemHolder("DEPARTMENT", DepartmentId: Reference(task)),
        PrepAssigneeType.NewHire => newHire,
        _ => new ItemHolder(RoleHr),
    };

    private static long? Reference(PrepTask task) => long.TryParse(task.AssigneeRef, out var id) ? id : null;

    /// <summary>The latest date when every document has one; null while any is missing.</summary>
    private static DateTimeOffset? LatestWhenAll(
        IReadOnlyList<(DocumentType Type, OnboardingDocument? Document)> documents, Func<OnboardingDocument?, DateTimeOffset?> date) =>
        documents.All(d => date(d.Document) is not null) ? documents.Max(d => date(d.Document)) : null;
}
