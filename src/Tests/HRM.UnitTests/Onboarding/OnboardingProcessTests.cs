using HRM.Onboarding.Domain;
using HRM.Onboarding.Interfaces;
using HRM.SharedKernel;

namespace HRM.UnitTests.Onboarding;

public class OnboardingProcessTests
{
    private static readonly WorkSchedule Schedule = WorkSchedule.From(new OnboardingOptions());
    private static readonly DateOnly Today = new(2026, 11, 23);
    private static readonly DateOnly Start = new(2026, 12, 1);
    private static readonly DateTimeOffset Now = new(2026, 11, 23, 2, 0, 0, TimeSpan.Zero);

    private static OnboardingProcess NewDraft()
    {
        var created = OnboardingProcess.Create("PRC-2611-001", "Batch 01/12/2026 · Technology Division",
            ProcessType.Batch, Start, Today, actorId: 7, Now);
        Assert.True(created.IsSuccess);
        return created.Value;
    }

    private static PersonDraft Person(string name, string? email = null, string? title = "Software Engineer", long? department = 31) =>
        new(name, email, title, department, ManagerId: null, PersonSource.Manual);

    private static StepDraft Step(string title, string? location = "Floor 5 · IT desk", int dayOffset = 0) =>
        new(title, StepPhase.Day1, dayOffset, new TimeOnly(11, 0), new TimeOnly(11, 30), false, location, null);

    [Fact]
    public void Create_rejects_start_date_that_is_not_after_today()
    {
        var result = OnboardingProcess.Create("PRC-2611-001", "Batch", ProcessType.Batch, Today, Today, 7, Now);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorCodes.ValidationFailed, result.ErrorCode);
        Assert.Equal("startDate", result.Errors.Single().Target);
    }

    [Fact]
    public void Publish_lists_every_br_onb_16_violation_at_once()
    {
        var process = NewDraft();
        process.AddPeople([Person("Nguyễn Hoàng Nam", department: null)], 7, Now);
        process.AddStep(Step("Receive laptop", location: null), Schedule, 7, Now);
        process.AddStep(Step("Sign contract", location: " "), Schedule, 7, Now);

        var violations = process.PublishViolations();

        Assert.Equal(3, violations.Count);
        Assert.All(violations, v => Assert.Equal(OnboardingProcess.PublishRule, v.Code));
        Assert.Contains(violations, v => v.Message.Contains("Receive laptop"));
        Assert.Contains(violations, v => v.Message.Contains("Sign contract"));
    }

    [Fact]
    public void Publish_moves_to_running_opens_one_case_per_person_and_sets_due_dates()
    {
        var process = NewDraft();
        process.AddPeople([Person("Nguyễn Hoàng Nam", "nam@example.vn"), Person("Trần Thu Hà", "ha@example.vn")], 7, Now);
        process.AddStep(Step("Receive laptop", dayOffset: 0), Schedule, 7, Now);

        var result = process.Publish(Schedule, 7, Now);

        Assert.True(result.IsSuccess);
        Assert.Equal(ProcessStatus.Running, process.Status);
        Assert.Equal(Now, process.PublishedAt);
        Assert.Equal(2, process.Cases.Count);
        // A step with an end time of 11:30 Vietnam time, D0 = 01/12/2026 → 04:30 UTC.
        Assert.Equal(new DateTimeOffset(2026, 12, 1, 4, 30, 0, TimeSpan.Zero), process.ActiveSteps.Single().DueAt);
    }

    [Fact]
    public void Publish_twice_is_a_business_conflict()
    {
        var process = NewDraft();
        process.AddPeople([Person("Nguyễn Hoàng Nam")], 7, Now);
        process.AddStep(Step("Receive laptop"), Schedule, 7, Now);
        Assert.True(process.Publish(Schedule, 7, Now).IsSuccess);

        var second = process.Publish(Schedule, 7, Now);

        Assert.True(second.IsFailure);
        Assert.Equal(ErrorCodes.BusinessConflict, second.ErrorCode);
    }

    [Fact]
    public void Changing_start_date_moves_every_unfinished_due_date()
    {
        var process = NewDraft();
        process.AddStep(Step("Receive laptop", dayOffset: 1), Schedule, 7, Now);
        var before = process.ActiveSteps.Single().DueAt;

        var changed = process.ChangeStartDate(new DateOnly(2026, 12, 7), Today, Schedule, 7, Now);

        Assert.True(changed.IsSuccess);
        var after = process.ActiveSteps.Single().DueAt;
        Assert.NotEqual(before, after);
        // New D0 2026-12-07 (Monday) + 1 working day = Tuesday 2026-12-08, 11:30 Vietnam time = 04:30 UTC.
        Assert.Equal(new DateTimeOffset(2026, 12, 8, 4, 30, 0, TimeSpan.Zero), after);
    }

    [Fact]
    public void Adding_people_after_publish_is_refused_for_now()
    {
        var process = NewDraft();
        process.AddPeople([Person("Nguyễn Hoàng Nam")], 7, Now);
        process.AddStep(Step("Receive laptop"), Schedule, 7, Now);
        Assert.True(process.Publish(Schedule, 7, Now).IsSuccess);

        var result = process.AddPeople([Person("Lê Minh Khang")], 7, Now);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorCodes.BusinessConflict, result.ErrorCode);
    }

    [Fact]
    public void Duplicate_email_in_the_same_process_is_rejected()
    {
        var process = NewDraft();
        process.AddPeople([Person("Nguyễn Hoàng Nam", "Nam@Example.vn")], 7, Now);

        var result = process.AddPeople([Person("Nguyễn Hoàng Nam 2", "nam@example.vn")], 7, Now);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorCodes.ValidationFailed, result.ErrorCode);
        Assert.Equal("people[0].email", result.Errors.Single().Target);
    }

    [Fact]
    public void Not_applicable_prep_task_requires_a_reason()
    {
        var process = NewDraft();
        var created = process.AddPrepTask(new PrepTaskDraft("Prepare laptop", PrepAssigneeType.Hr, null, 0, null), Schedule, 7, Now);
        Assert.True(created.IsSuccess);

        var withoutReason = process.UpdatePrepTask(created.Value.Id,
            new PrepTaskPatch(null, null, null, NotApplicableReason: " ", StepId: null, StepIdProvided: false), 7, Now);

        Assert.True(withoutReason.IsFailure);
        Assert.Equal(ErrorCodes.ValidationFailed, withoutReason.ErrorCode);
        Assert.Equal("notApplicableReason", withoutReason.Errors.Single().Target);
    }

    [Fact]
    public void Removing_a_person_requires_a_reason_of_at_least_three_characters()
    {
        var process = NewDraft();
        process.AddPeople([Person("Nguyễn Hoàng Nam")], 7, Now);
        var personId = process.People.Single().Id;

        var result = process.RemovePerson(personId, "ok", 7, Now);

        Assert.True(result.IsFailure);
        Assert.Equal(ErrorCodes.ValidationFailed, result.ErrorCode);
    }
}
