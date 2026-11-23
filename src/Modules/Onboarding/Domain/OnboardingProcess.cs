using HRM.SharedKernel;

namespace HRM.Onboarding.Domain;

/// <summary>
/// Aggregate gốc của process onboarding (ENT-ONB-001): người mới, chặng, việc chuẩn bị, hồ sơ.
/// Mọi thay đổi đi qua đây; hạn (<c>due_at</c>) do aggregate tính (BR-ENT-001).
/// <para>
/// Quy tắc phạm vi: sửa người mới, chặng, giá trị theo người và việc chuẩn bị chỉ khi process còn Nháp.
/// Sau phát hành chỉ đổi tên, đổi D0 và cập nhật việc chuẩn bị. Các thao tác sau phát hành cần ticket và
/// hồ sơ (BR-ONB-12) chưa có trong bản này.
/// </para>
/// </summary>
internal sealed class OnboardingProcess : AggregateRoot
{
    /// <summary>Mã rule nghiệp vụ dùng trong <c>violations[].rule</c> (BR-ONB-16).</summary>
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

    /// <summary>Đổi D0 và tính lại mọi hạn chưa xong (BR-ONB-03). Không đổi sau khi process đã kết thúc.</summary>
    public Result ChangeStartDate(DateOnly startDate, DateOnly today, WorkSchedule schedule, long actorId, DateTimeOffset now)
    {
        if (Status == ProcessStatus.Done)
        {
            return Result.Failure(ErrorCodes.BusinessConflict, Conflict("Process đã kết thúc, không đổi ngày đi làm."));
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
                    new Error(ErrorCodes.ValidationFailed, "Nhập họ tên người mới.", $"people[{i}].fullName"));
            }

            var email = ProcessPerson.NormalizeEmail(draft.Email);
            if (email is not null && !emails.Add(email))
            {
                return Result<IReadOnlyList<ProcessPerson>>.Failure(ErrorCodes.ValidationFailed,
                    new Error(ErrorCodes.ValidationFailed, $"Email {email} đã có trong process.", $"people[{i}].email"));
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
            return Result<ProcessPerson>.Failure(ErrorCodes.ResourceNotFound, NotFound("người mới", personId));
        }

        var email = ProcessPerson.NormalizeEmail(patch.Email);
        if (email is not null && ActivePeople.Any(p => p.Id != personId && string.Equals(p.Email, email, StringComparison.Ordinal)))
        {
            return Result<ProcessPerson>.Failure(ErrorCodes.ValidationFailed,
                new Error(ErrorCodes.ValidationFailed, $"Email {email} đã có trong process.", "email"));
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
                new Error(ErrorCodes.ValidationFailed, "Nhập lý do gỡ người mới (tối thiểu 3 ký tự).", "reason"));
        }

        if (Status != ProcessStatus.Draft)
        {
            return Result<ProcessPerson>.Failure(ErrorCodes.BusinessConflict,
                Conflict("Gỡ người mới sau phát hành cần đóng ticket và thu hồi tài sản (BR-ONB-12), chưa hỗ trợ ở bản này."));
        }

        var person = FindActivePerson(personId);
        if (person is null)
        {
            return Result<ProcessPerson>.Failure(ErrorCodes.ResourceNotFound, NotFound("người mới", personId));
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
            return Result<ProcessStep>.Failure(ErrorCodes.ResourceNotFound, NotFound("chặng", stepId));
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

    /// <summary>Xoá mềm chặng (ENT-ONB-001 mục 16). Việc chuẩn bị đang gắn chặng này được giữ nguyên.</summary>
    public Result DeleteStep(long stepId, long actorId, DateTimeOffset now)
    {
        if (!IsDraft)
        {
            return Result.Failure(ErrorCodes.BusinessConflict, DraftOnly());
        }

        var step = FindActiveStep(stepId);
        if (step is null)
        {
            return Result.Failure(ErrorCodes.ResourceNotFound, NotFound("chặng", stepId));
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
            return Result<ProcessStep>.Failure(ErrorCodes.ResourceNotFound, NotFound("chặng", stepId));
        }

        var seen = new HashSet<long>();
        foreach (var (personId, _) in values)
        {
            if (!seen.Add(personId))
            {
                return Result<ProcessStep>.Failure(ErrorCodes.ValidationFailed,
                    new Error(ErrorCodes.ValidationFailed, "Mỗi người chỉ có một giá trị trong một nhóm.", $"person:{personId}"));
            }

            if (FindActivePerson(personId) is null)
            {
                return Result<ProcessStep>.Failure(ErrorCodes.ValidationFailed,
                    new Error(ErrorCodes.ValidationFailed, "Người mới không thuộc process hoặc đã bị gỡ.", $"person:{personId}"));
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
                new Error(ErrorCodes.ValidationFailed, "Chặng được chọn không tồn tại trong process.", "stepId"));
        }

        var task = new PrepTask(Id, draft, schedule, StartDate);
        _prepTasks.Add(task);
        Touch(actorId, now);
        return Result<PrepTask>.Success(task);
    }

    /// <summary>
    /// Cập nhật việc chuẩn bị. Được phép sau phát hành. "Không áp dụng" phải kèm lý do (BR-ONB-04).
    /// </summary>
    public Result<PrepTask> UpdatePrepTask(long prepTaskId, PrepTaskPatch patch, long actorId, DateTimeOffset now)
    {
        var task = _prepTasks.FirstOrDefault(t => t.Id == prepTaskId);
        if (task is null)
        {
            return Result<PrepTask>.Failure(ErrorCodes.ResourceNotFound, NotFound("việc chuẩn bị", prepTaskId));
        }

        var stepId = patch.StepIdProvided ? patch.StepId : task.StepId;
        if (patch.StepIdProvided && stepId is { } newStep && FindActiveStep(newStep) is null)
        {
            return Result<PrepTask>.Failure(ErrorCodes.ValidationFailed,
                new Error(ErrorCodes.ValidationFailed, "Chặng được chọn không tồn tại trong process.", "stepId"));
        }

        if (patch.NotApplicableReason is not null)
        {
            if (string.IsNullOrWhiteSpace(patch.NotApplicableReason))
            {
                return Result<PrepTask>.Failure(ErrorCodes.ValidationFailed,
                    new Error(ErrorCodes.ValidationFailed, "Ghi lý do khi chọn Không áp dụng.", "notApplicableReason"));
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

    /// <summary>Các điều kiện phát hành (BR-ONB-16). Trả danh sách rỗng khi đủ điều kiện.</summary>
    public IReadOnlyList<Error> PublishViolations()
    {
        var violations = new List<Error>();

        if (!ActivePeople.Any(p => p.IsComplete))
        {
            violations.Add(new Error(PublishRule,
                "Cần ít nhất một người mới đủ họ tên, chức danh và phòng ban.", $"process:{Id}"));
        }

        foreach (var step in ActiveSteps.Where(s => string.IsNullOrWhiteSpace(s.Location)))
        {
            violations.Add(new Error(PublishRule,
                $"Chặng \"{step.Title}\" chưa có địa điểm.", $"step:{step.Id}"));
        }

        return violations;
    }

    /// <summary>
    /// Phát hành: DRAFT → RUNNING, mở một hồ sơ cho mỗi người mới đang hoạt động (BR-ONB-01).
    /// Người gọi phải kiểm BR-ONB-16 và BR-ONB-01 trước (<see cref="PublishViolations"/>).
    /// </summary>
    public Result Publish(WorkSchedule schedule, long actorId, DateTimeOffset now)
    {
        if (!IsDraft)
        {
            return Result.Failure(ErrorCodes.BusinessConflict, Conflict("Process đã được phát hành."));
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

    /// <summary>Email của người đang hoạt động, dùng cho kiểm BR-ONB-01 ở tầng ứng dụng.</summary>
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
            return new Error(ErrorCodes.ValidationFailed, "Nhập tên process.", "name");
        }

        return name.Trim().Length > MaxNameLength
            ? new Error(ErrorCodes.ValidationFailed, $"Tên process tối đa {MaxNameLength} ký tự.", "name")
            : null;
    }

    private static Error? ValidateStepTimes(StepDraft draft)
    {
        if (draft.StartTime is { } start && draft.EndTime is { } end && end <= start)
        {
            return new Error(ErrorCodes.ValidationFailed, "Giờ kết thúc phải sau giờ bắt đầu.", "endTime");
        }

        return null;
    }

    private static Error StartDateMustBeFuture() =>
        new(ErrorCodes.ValidationFailed, "Ngày đi làm (D0) phải sau hôm nay.", "startDate");

    private Error DraftOnly() =>
        Conflict("Chỉ sửa khi process còn Nháp.");

    private Error Conflict(string message) =>
        new(ErrorCodes.BusinessConflict, message, $"process:{Id}");

    private static Error NotFound(string what, long id) =>
        new(ErrorCodes.ResourceNotFound, $"Không tìm thấy {what} {id}.", null);
}
