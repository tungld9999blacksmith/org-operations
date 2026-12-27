using HRM.SharedKernel;

namespace HRM.Onboarding.Domain;

/// <summary>
/// Onboarding template (ENT-ONB-006, table <c>onb_template</c>). The template id stays the same across versions;
/// each save adds an immutable <see cref="TemplateVersion"/> (AC-UC-ONB-01). The header keeps a copy of the latest
/// version's name, scope and effective date so the list does not need to read the versions.
/// <para>
/// A process copies the steps of the version effective on its creation date and stores
/// <c>template_id</c> and <c>template_version_no</c> (BR-ONB-02). Later versions never change a process that exists.
/// </para>
/// </summary>
internal sealed class OnboardingTemplate : AggregateRoot
{
    public const int MaxNameLength = 200;
    public const int MaxScopeLength = 100;

    private readonly List<TemplateVersion> _versions = [];

    private OnboardingTemplate() { }

    private OnboardingTemplate(long actorId, DateTimeOffset now)
    {
        CreatedAt = now;
        CreatedBy = actorId;
    }

    public string Name { get; private set; } = string.Empty;
    public string? PositionGroup { get; private set; }
    public long? DepartmentId { get; private set; }
    public string? Location { get; private set; }
    public string? ContractType { get; private set; }
    public int VersionNo { get; private set; }
    public DateOnly EffectiveFrom { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public long CreatedBy { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public long UpdatedBy { get; private set; }

    public IReadOnlyCollection<TemplateVersion> Versions => _versions.AsReadOnly();

    public TemplateVersion LatestVersion => _versions.OrderByDescending(v => v.VersionNo).First();

    /// <summary>Creates a template with its first version (versionNo = 1).</summary>
    public static Result<OnboardingTemplate> Create(TemplateDraft draft, long actorId, DateTimeOffset now)
    {
        var template = new OnboardingTemplate(actorId, now);
        var added = template.AddVersion(draft, actorId, now);
        return added.IsSuccess
            ? Result<OnboardingTemplate>.Success(template)
            : Result<OnboardingTemplate>.Failure(added.ErrorCode ?? ErrorCodes.ValidationFailed, added.Errors.ToArray());
    }

    /// <summary>
    /// Adds a new version (versionNo + 1). Earlier versions are kept unchanged, so processes created from them keep
    /// their steps (BR-ONB-02). Two versions of one template cannot share an effective date: the choice would be ambiguous.
    /// </summary>
    public Result<TemplateVersion> AddVersion(TemplateDraft draft, long actorId, DateTimeOffset now)
    {
        var errors = Validate(draft);
        if (errors.Count > 0)
        {
            return Result<TemplateVersion>.Failure(ErrorCodes.ValidationFailed, errors.ToArray());
        }

        if (_versions.Any(v => v.EffectiveFrom == draft.EffectiveFrom))
        {
            return Result<TemplateVersion>.Failure(ErrorCodes.BusinessConflict,
                new Error(ErrorCodes.BusinessConflict,
                    $"The template already has a version effective from {draft.EffectiveFrom:dd/MM/yyyy}. Select a different effective date.",
                    "effectiveFrom"));
        }

        var versionNo = _versions.Count == 0 ? 1 : _versions.Max(v => v.VersionNo) + 1;
        var version = new TemplateVersion(versionNo, draft, actorId, now);
        _versions.Add(version);

        Name = version.Name;
        PositionGroup = version.PositionGroup;
        DepartmentId = version.DepartmentId;
        Location = version.Location;
        ContractType = version.ContractType;
        VersionNo = versionNo;
        EffectiveFrom = version.EffectiveFrom;
        UpdatedAt = now;
        UpdatedBy = actorId;
        Version++;

        return Result<TemplateVersion>.Success(version);
    }

    /// <summary>
    /// The version in force on <paramref name="date"/>: the latest effective date on or before it
    /// (ties cannot happen, see <see cref="AddVersion"/>). <c>null</c> when every version starts later.
    /// </summary>
    public TemplateVersion? EffectiveOn(DateOnly date) =>
        _versions
            .Where(v => v.EffectiveFrom <= date)
            .OrderByDescending(v => v.EffectiveFrom)
            .FirstOrDefault();

    private static List<Error> Validate(TemplateDraft draft)
    {
        var errors = new List<Error>();

        if (string.IsNullOrWhiteSpace(draft.Name))
        {
            errors.Add(new Error(ErrorCodes.ValidationFailed, "Enter the template name.", "name"));
        }
        else if (draft.Name.Trim().Length > MaxNameLength)
        {
            errors.Add(new Error(ErrorCodes.ValidationFailed, $"The template name can have at most {MaxNameLength} characters.", "name"));
        }

        if (draft.EffectiveFrom == default)
        {
            errors.Add(new Error(ErrorCodes.ValidationFailed, "Select the effective date.", "effectiveFrom"));
        }

        if (draft.Steps.Count == 0)
        {
            errors.Add(new Error(ErrorCodes.ValidationFailed, "Add at least one step.", "steps"));
        }

        for (var i = 0; i < draft.Steps.Count; i++)
        {
            var step = draft.Steps[i];
            if (string.IsNullOrWhiteSpace(step.Title))
            {
                errors.Add(new Error(ErrorCodes.ValidationFailed, "Enter the step name.", $"steps[{i}].title"));
            }

            // AC-UC-ONB-01: a step without a responsible party is rejected with a field error.
            if (step.DefaultDepartmentId is null)
            {
                errors.Add(new Error(ErrorCodes.ValidationFailed, "Select the department responsible for the step.", $"steps[{i}].defaultDepartmentId"));
            }

            if (step.StartTime is { } start && step.EndTime is { } end && end <= start)
            {
                errors.Add(new Error(ErrorCodes.ValidationFailed, "The end time must be after the start time.", $"steps[{i}].endTime"));
            }

            for (var j = 0; j < step.Outcomes.Count; j++)
            {
                if (string.IsNullOrWhiteSpace(step.Outcomes[j]))
                {
                    errors.Add(new Error(ErrorCodes.ValidationFailed, "Enter the expected result.", $"steps[{i}].outcomes[{j}]"));
                }
            }
        }

        return errors;
    }
}

/// <summary>One immutable version of a template (<c>onb_template_version</c>).</summary>
internal sealed class TemplateVersion : Entity
{
    private readonly List<TemplateStep> _steps = [];

    private TemplateVersion() { }

    internal TemplateVersion(int versionNo, TemplateDraft draft, long actorId, DateTimeOffset now)
    {
        VersionNo = versionNo;
        Name = draft.Name.Trim();
        PositionGroup = Trim(draft.PositionGroup);
        DepartmentId = draft.DepartmentId;
        Location = Trim(draft.Location);
        ContractType = Trim(draft.ContractType);
        EffectiveFrom = draft.EffectiveFrom;
        CreatedAt = now;
        CreatedBy = actorId;

        for (var i = 0; i < draft.Steps.Count; i++)
        {
            _steps.Add(new TemplateStep(i + 1, draft.Steps[i]));
        }
    }

    public long TemplateId { get; private set; }
    public int VersionNo { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string? PositionGroup { get; private set; }
    public long? DepartmentId { get; private set; }
    public string? Location { get; private set; }
    public string? ContractType { get; private set; }
    public DateOnly EffectiveFrom { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public long CreatedBy { get; private set; }

    public IReadOnlyList<TemplateStep> Steps => _steps.OrderBy(s => s.SortOrder).ToList();

    internal static string? Trim(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();
}

/// <summary>Step of a template version (<c>onb_template_step</c>). Copied into <c>onb_step</c> when a process is created.</summary>
internal sealed class TemplateStep : Entity
{
    private readonly List<TemplateOutcome> _outcomes = [];

    private TemplateStep() { }

    internal TemplateStep(int sortOrder, TemplateStepDraft draft)
    {
        SortOrder = sortOrder;
        Title = draft.Title.Trim();
        Phase = draft.Phase;
        DayOffset = draft.DayOffset;
        StartTime = draft.StartTime;
        EndTime = draft.EndTime;
        DefaultDepartmentId = draft.DefaultDepartmentId;
        Required = draft.Required;
        CreatesTicket = draft.CreatesTicket;

        for (var i = 0; i < draft.Outcomes.Count; i++)
        {
            _outcomes.Add(new TemplateOutcome(i + 1, draft.Outcomes[i].Trim()));
        }
    }

    public long TemplateVersionId { get; private set; }
    public int SortOrder { get; private set; }
    public string Title { get; private set; } = string.Empty;
    public StepPhase Phase { get; private set; }
    public int DayOffset { get; private set; }
    public TimeOnly? StartTime { get; private set; }
    public TimeOnly? EndTime { get; private set; }
    public long? DefaultDepartmentId { get; private set; }
    public bool Required { get; private set; }
    public bool CreatesTicket { get; private set; }

    public IReadOnlyList<TemplateOutcome> Outcomes => _outcomes.OrderBy(o => o.SortOrder).ToList();

    /// <summary>The process step this template step produces. Location and new-hire action are filled in by HR before publishing (BR-ONB-16).</summary>
    public StepDraft ToStepDraft() =>
        new(Title, Phase, DayOffset, StartTime, EndTime, IsDeadlineOnly: false, Location: null, NewHireAction: null,
            DefaultDepartmentId, CreatesTicket, Outcomes.Select(o => o.Text).ToList());
}

/// <summary>Expected result of a template step (<c>onb_template_outcome</c>). Used when tickets are generated (FEAT-ONB-002).</summary>
internal sealed class TemplateOutcome : Entity
{
    private TemplateOutcome() { }

    internal TemplateOutcome(int sortOrder, string text)
    {
        SortOrder = sortOrder;
        Text = text;
    }

    public long TemplateStepId { get; private set; }
    public int SortOrder { get; private set; }
    public string Text { get; private set; } = string.Empty;
}

/// <summary>Template data for create or a new version. Matches <c>TemplateWrite</c> in openapi.yaml.</summary>
internal sealed record TemplateDraft(
    string Name,
    string? PositionGroup,
    long? DepartmentId,
    string? Location,
    string? ContractType,
    DateOnly EffectiveFrom,
    IReadOnlyList<TemplateStepDraft> Steps);

internal sealed record TemplateStepDraft(
    string Title,
    StepPhase Phase,
    int DayOffset,
    TimeOnly? StartTime,
    TimeOnly? EndTime,
    long? DefaultDepartmentId,
    bool Required,
    bool CreatesTicket,
    IReadOnlyList<string> Outcomes);
