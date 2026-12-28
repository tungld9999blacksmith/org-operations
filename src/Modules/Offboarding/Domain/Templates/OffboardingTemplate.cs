namespace HRM.Offboarding.Domain.Templates;

/// <summary>Steps for one kind of departure (<c>ofb_template</c>). Filled by a migration from <see cref="TemplateCatalog"/>.</summary>
internal sealed class OffboardingTemplate : Entity
{
    private readonly List<OffboardingTemplateStep> _steps = [];

    private OffboardingTemplate() { }

    public string Name { get; private set; } = string.Empty;

    /// <summary>The reasons this template is chosen for by default, for example "Resignation,ContractEnd".</summary>
    public string DefaultForReasons { get; private set; } = string.Empty;

    public IReadOnlyCollection<OffboardingTemplateStep> Steps => _steps.AsReadOnly();

    public bool IsDefaultFor(ResignationReason reason) => DefaultForReasons.Split(',').Contains(reason.ToString());
}

internal sealed class OffboardingTemplateStep : Entity
{
    private OffboardingTemplateStep() { }

    public long TemplateId { get; private set; }
    public int SortOrder { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public OffboardingPhase Phase { get; private set; }
    public int LwdOffset { get; private set; }
    public StepPurpose Purpose { get; private set; }
    public string Location { get; private set; } = string.Empty;

    /// <summary>Null: HR does the step and no ticket is sent.</summary>
    public string? DepartmentCode { get; private set; }
    public string Outcome { get; private set; } = string.Empty;
    public OutcomeAssigneeType OutcomeAssignee { get; private set; }
    public string? LeaverAction { get; private set; }

    public StepDraft ToDraft(Func<string, long?> departmentId)
    {
        var owner = DepartmentCode is null ? null : departmentId(DepartmentCode);
        var assignee = OutcomeAssignee == OutcomeAssigneeType.Leaver ? null : owner ?? departmentId(TemplateCatalog.HrDepartment);
        return new StepDraft(Title, Phase, LwdOffset, IsDeadlineOnly: true, Location: Location, LeaverAction: LeaverAction, Purpose: Purpose,
            OwnerDepartmentId: owner, Outcomes: [new OutcomeDraft(Outcome, OutcomeAssignee, assignee)]);
    }
}
