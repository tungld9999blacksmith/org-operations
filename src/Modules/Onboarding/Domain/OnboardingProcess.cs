using HRM.SharedKernel;

namespace HRM.Onboarding.Domain;

/// <summary>
/// Root aggregate of the onboarding process (ENT-ONB-001): new hires, steps, preparation tasks, cases.
/// All changes go through here; the deadline (<c>due_at</c>) is calculated by the aggregate (BR-ENT-001).
/// <para>
/// Scope rule: new hires, steps, per-person values and preparation tasks can be edited only while the process is Draft.
/// After publishing, only the name, D0 and preparation tasks can change. Other post-publish operations need a ticket and
/// cases (BR-ONB-12) are not in this version.
/// </para>
/// </summary>
internal sealed class OnboardingProcess : AggregateRoot
{
    /// <summary>Business rule codes used in <c>violations[].rule</c> (BR-ONB-16).</summary>
    public const string PublishRule = "BR-ONB-16";

    public const int MaxNameLength = 200;

    private readonly List<ProcessPerson> _people = [];
    private readonly List<ProcessStep> _steps = [];
    private readonly List<PrepTask> _prepTasks = [];
    private readonly List<OnboardingCase> _cases = [];

    private OnboardingProcess() { }

    private OnboardingProcess(string code, string name, ProcessType type, DateOnly startDate, long actorId, DateTimeOffset now)
    {
        Code = code;
        Name = name.Trim();
        Type = type;
        StartDate = startDate;
        Status = ProcessStatus.Draft;
        CreatedAt = now;
        CreatedBy = actorId;
        UpdatedAt = now;
        UpdatedBy = actorId;
    }

    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public ProcessType Type { get; private set; }
    public DateOnly StartDate { get; private set; }
    public ProcessStatus Status { get; private set; }
    public DateTimeOffset? PublishedAt { get; private set; }

    /// <summary>Template the steps were generated from, and its version (BR-ONB-02). Both null for a process built by hand.</summary>
    public long? TemplateId { get; private set; }
    public int? TemplateVersionNo { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public long CreatedBy { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }
    public long UpdatedBy { get; private set; }

    public bool IsDraft => Status == ProcessStatus.Draft;

    public IReadOnlyCollection<ProcessPerson> People => _people.AsReadOnly();
    public IReadOnlyCollection<ProcessStep> Steps => _steps.AsReadOnly();
    public IReadOnlyCollection<PrepTask> PrepTasks => _prepTasks.AsReadOnly();
    public IReadOnlyCollection<OnboardingCase> Cases => _cases.AsReadOnly();

    public IReadOnlyList<ProcessPerson> ActivePeople => _people.Where(p => p.IsActive).ToList();
    public IReadOnlyList<ProcessStep> ActiveSteps =>
        _steps.Where(s => s.IsActive).OrderBy(s => s.SortOrder).ThenBy(s => s.Id).ToList();

    public static Result<OnboardingProcess> Create(
        string code, string name, ProcessType type, DateOnly startDate, DateOnly today, long actorId, DateTimeOffset now)
    {
        var nameError = ValidateName(name);
        if (nameError is not null)
        {
            return Result<OnboardingProcess>.Failure(ErrorCodes.ValidationFailed, nameError);
        }

        if (startDate <= today)
        {
            return Result<OnboardingProcess>.Failure(ErrorCodes.ValidationFailed, StartDateMustBeFuture());
        }

        return Result<OnboardingProcess>.Success(new OnboardingProcess(code, name, type, startDate, actorId, now));
    }

    public Result Rename(string name, long actorId, DateTimeOffset now)
    {
        var nameError = ValidateName(name);
        if (nameError is not null)
        {
            return Result.Failure(ErrorCodes.ValidationFailed, nameError);
        }

        Name = name.Trim();
        Touch(actorId, now);
        return Result.Success();
    }

    /// <summary>Changes D0 and recalculates every unfinished deadline (BR-ONB-03). Cannot change after the process has finished.</summary>
    public Result ChangeStartDate(DateOnly startDate, DateOnly today, WorkSchedule schedule, long actorId, DateTimeOffset now)
    {
        if (Status == ProcessStatus.Done)
        {
            return Result.Failure(ErrorCodes.BusinessConflict, Conflict("The process has ended; the start date cannot be changed."));
        }

        if (startDate <= today)
        {
            return Result.Failure(ErrorCodes.ValidationFailed, StartDateMustBeFuture());
        }

        StartDate = startDate;
        foreach (var step in ActiveSteps)
        {
            step.Reschedule(schedule, startDate);
        }

        foreach (var task in _prepTasks)
        {
            task.Reschedule(schedule, startDate);
        }

        Touch(actorId, now);
        return Result.Success();
    }

    /// <summary>
    /// Copies the steps of a template version into a new Draft process and records which version was used (BR-ONB-02).
    /// Only once, before any step exists: the template is applied at creation, not later.
    /// </summary>
    public Result ApplyTemplate(long templateId, TemplateVersion version, WorkSchedule schedule, long actorId, DateTimeOffset now)
    {
        if (!IsDraft || TemplateId is not null || _steps.Count > 0)
        {
            return Result.Failure(ErrorCodes.BusinessConflict, Conflict("A template can only be applied when the process is created."));
        }

        foreach (var templateStep in version.Steps)
        {
            var added = AddStep(templateStep.ToStepDraft(), schedule, actorId, now);
            if (added.IsFailure)
            {
                return Result.Failure(added.ErrorCode ?? ErrorCodes.ValidationFailed, added.Errors.ToArray());
            }
        }

        TemplateId = templateId;
        TemplateVersionNo = version.VersionNo;
        Touch(actorId, now);
        return Result.Success();
    }

    public Result<IReadOnlyList<ProcessPerson>> AddPeople(IReadOnlyList<PersonDraft> drafts, long actorId, DateTimeOffset now)
    {
        if (!IsDraft)
        {
            return Result<IReadOnlyList<ProcessPerson>>.Failure(ErrorCodes.BusinessConflict, DraftOnly());
        }

        var emails = ActivePeople
            .Select(p => p.Email)
            .OfType<string>()
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var added = new List<ProcessPerson>(drafts.Count);
        for (var i = 0; i < drafts.Count; i++)
        {
            var draft = drafts[i];
            if (string.IsNullOrWhiteSpace(draft.FullName))
            {
                return Result<IReadOnlyList<ProcessPerson>>.Failure(ErrorCodes.ValidationFailed,
                    new Error(ErrorCodes.ValidationFailed, "Enter the new hire’s full name.", $"people[{i}].fullName"));
            }

            var email = ProcessPerson.NormalizeEmail(draft.Email);
            if (email is not null && !emails.Add(email))
            {
                return Result<IReadOnlyList<ProcessPerson>>.Failure(ErrorCodes.ValidationFailed,
                    new Error(ErrorCodes.ValidationFailed, $"Email {email} is already in the process.", $"people[{i}].email"));
            }

            var person = new ProcessPerson(Id, draft);
            _people.Add(person);
            added.Add(person);
        }

        Touch(actorId, now);
        return Result<IReadOnlyList<ProcessPerson>>.Success(added);
    }

    public Result<ProcessPerson> UpdatePerson(long personId, PersonPatch patch, long actorId, DateTimeOffset now)
    {
        if (!IsDraft)
        {
            return Result<ProcessPerson>.Failure(ErrorCodes.BusinessConflict, DraftOnly());
        }

        var person = FindActivePerson(personId);
        if (person is null)
        {
            return Result<ProcessPerson>.Failure(ErrorCodes.ResourceNotFound, NotFound("new hire", personId));
        }

        var email = ProcessPerson.NormalizeEmail(patch.Email);
        if (email is not null && ActivePeople.Any(p => p.Id != personId && string.Equals(p.Email, email, StringComparison.Ordinal)))
        {
            return Result<ProcessPerson>.Failure(ErrorCodes.ValidationFailed,
                new Error(ErrorCodes.ValidationFailed, $"Email {email} is already in the process.", "email"));
        }

        person.Apply(patch);
        Touch(actorId, now);
        return Result<ProcessPerson>.Success(person);
    }

    public Result<ProcessPerson> RemovePerson(long personId, string reason, long actorId, DateTimeOffset now)
    {
        if (string.IsNullOrWhiteSpace(reason) || reason.Trim().Length < 3)
        {
            return Result<ProcessPerson>.Failure(ErrorCodes.ValidationFailed,
                new Error(ErrorCodes.ValidationFailed, "Enter the reason for removing the new hire (at least 3 characters).", "reason"));
        }

        if (Status != ProcessStatus.Draft)
        {
            return Result<ProcessPerson>.Failure(ErrorCodes.BusinessConflict,
                Conflict("Removing a new hire after publishing requires closing tickets and recovering assets (BR-ONB-12), which this version does not support yet."));
        }

        var person = FindActivePerson(personId);
        if (person is null)
        {
            return Result<ProcessPerson>.Failure(ErrorCodes.ResourceNotFound, NotFound("new hire", personId));
        }

        person.Remove(reason);
        Touch(actorId, now);
        return Result<ProcessPerson>.Success(person);
    }

    public Result<ProcessStep> AddStep(StepDraft draft, WorkSchedule schedule, long actorId, DateTimeOffset now)
    {
        if (!IsDraft)
        {
            return Result<ProcessStep>.Failure(ErrorCodes.BusinessConflict, DraftOnly());
        }

        var timeError = ValidateStepTimes(draft);
        if (timeError is not null)
        {
            return Result<ProcessStep>.Failure(ErrorCodes.ValidationFailed, timeError);
        }

        var sortOrder = _steps.Count == 0 ? 1 : _steps.Max(s => s.SortOrder) + 1;
        var step = new ProcessStep(Id, sortOrder, draft, schedule, StartDate);
        _steps.Add(step);
        Touch(actorId, now);
        return Result<ProcessStep>.Success(step);
    }

    public Result<ProcessStep> UpdateStep(long stepId, StepDraft draft, WorkSchedule schedule, long actorId, DateTimeOffset now)
    {
        if (!IsDraft)
        {
            return Result<ProcessStep>.Failure(ErrorCodes.BusinessConflict, DraftOnly());
        }

        var step = FindActiveStep(stepId);
        if (step is null)
        {
            return Result<ProcessStep>.Failure(ErrorCodes.ResourceNotFound, NotFound("step", stepId));
        }

        var timeError = ValidateStepTimes(draft);
        if (timeError is not null)
        {
            return Result<ProcessStep>.Failure(ErrorCodes.ValidationFailed, timeError);
        }

        step.Apply(draft, schedule, StartDate);
        Touch(actorId, now);
        return Result<ProcessStep>.Success(step);
    }

    /// <summary>Soft-deletes a step (ENT-ONB-001 section 16). Preparation tasks linked to this step are kept as they are.</summary>
    public Result DeleteStep(long stepId, long actorId, DateTimeOffset now)
    {
        if (!IsDraft)
        {
            return Result.Failure(ErrorCodes.BusinessConflict, DraftOnly());
        }

        var step = FindActiveStep(stepId);
        if (step is null)
        {
            return Result.Failure(ErrorCodes.ResourceNotFound, NotFound("step", stepId));
        }

        step.SoftDelete(now);
        Touch(actorId, now);
        return Result.Success();
    }

    public Result<ProcessStep> SetStepVariants(
        long stepId, VariantKind kind, IReadOnlyList<(long PersonId, string Value)> values, long actorId, DateTimeOffset now)
    {
        if (!IsDraft)
        {
            return Result<ProcessStep>.Failure(ErrorCodes.BusinessConflict, DraftOnly());
        }

        var step = FindActiveStep(stepId);
        if (step is null)
        {
            return Result<ProcessStep>.Failure(ErrorCodes.ResourceNotFound, NotFound("step", stepId));
        }

        var seen = new HashSet<long>();
        foreach (var (personId, _) in values)
        {
            if (!seen.Add(personId))
            {
                return Result<ProcessStep>.Failure(ErrorCodes.ValidationFailed,
                    new Error(ErrorCodes.ValidationFailed, "Each person can only have one value in a group.", $"person:{personId}"));
            }

            if (FindActivePerson(personId) is null)
            {
                return Result<ProcessStep>.Failure(ErrorCodes.ValidationFailed,
                    new Error(ErrorCodes.ValidationFailed, "The new hire is not in the process or has been removed.", $"person:{personId}"));
            }
        }

        step.ReplaceVariants(kind, values);
        Touch(actorId, now);
        return Result<ProcessStep>.Success(step);
    }

    public Result<PrepTask> AddPrepTask(PrepTaskDraft draft, WorkSchedule schedule, long actorId, DateTimeOffset now)
    {
        if (!IsDraft)
        {
            return Result<PrepTask>.Failure(ErrorCodes.BusinessConflict, DraftOnly());
        }

        if (draft.StepId is { } stepId && FindActiveStep(stepId) is null)
        {
            return Result<PrepTask>.Failure(ErrorCodes.ValidationFailed,
                new Error(ErrorCodes.ValidationFailed, "The selected step does not exist in the process.", "stepId"));
        }

        var task = new PrepTask(Id, draft, schedule, StartDate);
        _prepTasks.Add(task);
        Touch(actorId, now);
        return Result<PrepTask>.Success(task);
    }

    /// <summary>
    /// Updates a preparation task. Allowed after publishing. "Not applicable" requires a reason (BR-ONB-04).
    /// </summary>
    public Result<PrepTask> UpdatePrepTask(long prepTaskId, PrepTaskPatch patch, long actorId, DateTimeOffset now)
    {
        var task = _prepTasks.FirstOrDefault(t => t.Id == prepTaskId);
        if (task is null)
        {
            return Result<PrepTask>.Failure(ErrorCodes.ResourceNotFound, NotFound("prep task", prepTaskId));
        }

        var stepId = patch.StepIdProvided ? patch.StepId : task.StepId;
        if (patch.StepIdProvided && stepId is { } newStep && FindActiveStep(newStep) is null)
        {
            return Result<PrepTask>.Failure(ErrorCodes.ValidationFailed,
                new Error(ErrorCodes.ValidationFailed, "The selected step does not exist in the process.", "stepId"));
        }

        if (patch.NotApplicableReason is not null)
        {
            if (string.IsNullOrWhiteSpace(patch.NotApplicableReason))
            {
                return Result<PrepTask>.Failure(ErrorCodes.ValidationFailed,
                    new Error(ErrorCodes.ValidationFailed, "Enter a reason when you select Not applicable.", "notApplicableReason"));
            }

            task.MarkNotApplicable(patch.NotApplicableReason, actorId, now);
        }
        else if (patch.Done == true)
        {
            task.MarkDone(actorId, now);
        }
        else if (patch.Done == false)
        {
            task.Reopen();
        }

        task.Reassign(patch.AssigneeType ?? task.AssigneeType, patch.AssigneeRef ?? task.AssigneeRef, stepId);
        Touch(actorId, now);
        return Result<PrepTask>.Success(task);
    }

    /// <summary>Publish conditions (BR-ONB-16). Returns an empty list when all conditions are met.</summary>
    public IReadOnlyList<Error> PublishViolations()
    {
        var violations = new List<Error>();

        if (!ActivePeople.Any(p => p.IsComplete))
        {
            violations.Add(new Error(PublishRule,
                "At least one new hire with a full name, job title and department is required.", $"process:{Id}"));
        }

        foreach (var step in ActiveSteps.Where(s => string.IsNullOrWhiteSpace(s.Location)))
        {
            violations.Add(new Error(PublishRule,
                $"Step \"{step.Title}\" has no location.", $"step:{step.Id}"));
        }

        return violations;
    }

    /// <summary>
    /// Publish: DRAFT → RUNNING, opens one case for each active new hire (BR-ONB-01).
    /// The caller must check BR-ONB-16 and BR-ONB-01 first (<see cref="PublishViolations"/>).
    /// </summary>
    public Result Publish(WorkSchedule schedule, long actorId, DateTimeOffset now)
    {
        if (!IsDraft)
        {
            return Result.Failure(ErrorCodes.BusinessConflict, Conflict("The process has already been published."));
        }

        var violations = PublishViolations();
        if (violations.Count > 0)
        {
            return Result.Failure(ErrorCodes.PublishValidationFailed, violations.ToArray());
        }

        Status = ProcessStatus.Running;
        PublishedAt = now;

        foreach (var step in ActiveSteps)
        {
            step.Reschedule(schedule, StartDate);
        }

        foreach (var task in _prepTasks)
        {
            task.Reschedule(schedule, StartDate);
        }

        foreach (var person in ActivePeople)
        {
            _cases.Add(new OnboardingCase(Id, person.Id, now));
        }

        Touch(actorId, now);
        return Result.Success();
    }

    /// <summary>Email of the active person, used for the BR-ONB-01 check in the application layer.</summary>
    public IReadOnlyList<string> ActiveEmails() =>
        ActivePeople.Select(p => p.Email).OfType<string>().ToList();

    public ProcessStep? FindActiveStep(long stepId) =>
        _steps.FirstOrDefault(s => s.Id == stepId && s.IsActive);

    public ProcessPerson? FindActivePerson(long personId) =>
        _people.FirstOrDefault(p => p.Id == personId && p.IsActive);

    private void Touch(long actorId, DateTimeOffset now)
    {
        UpdatedAt = now;
        UpdatedBy = actorId;
        Version++;
    }

    private static Error? ValidateName(string? name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return new Error(ErrorCodes.ValidationFailed, "Enter the process name.", "name");
        }

        return name.Trim().Length > MaxNameLength
            ? new Error(ErrorCodes.ValidationFailed, $"The process name can have at most {MaxNameLength} characters.", "name")
            : null;
    }

    private static Error? ValidateStepTimes(StepDraft draft)
    {
        if (draft.StartTime is { } start && draft.EndTime is { } end && end <= start)
        {
            return new Error(ErrorCodes.ValidationFailed, "The end time must be after the start time.", "endTime");
        }

        return null;
    }

    private static Error StartDateMustBeFuture() =>
        new(ErrorCodes.ValidationFailed, "The start date (D0) must be after today.", "startDate");

    private Error DraftOnly() =>
        Conflict("Editing is only possible while the process is a Draft.");

    private Error Conflict(string message) =>
        new(ErrorCodes.BusinessConflict, message, $"process:{Id}");

    private static Error NotFound(string what, long id) =>
        new(ErrorCodes.ResourceNotFound, $"Not found {what} {id}.", null);
}
