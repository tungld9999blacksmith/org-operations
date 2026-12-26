using HRM.Onboarding.Domain;
using HRM.Onboarding.Interfaces;
using HRM.SharedKernel;

namespace HRM.UnitTests.Onboarding;

public class OnboardingTemplateTests
{
    private static readonly WorkSchedule Schedule = WorkSchedule.From(new OnboardingOptions());
    private static readonly DateOnly Today = new(2026, 11, 23);
    private static readonly DateTimeOffset Now = new(2026, 11, 23, 2, 0, 0, TimeSpan.Zero);

    private static TemplateStepDraft Step(string title, long? department = 31, params string[] outcomes) =>
        new(title, StepPhase.Day1, 0, new TimeOnly(9, 0), new TimeOnly(11, 0), department, Required: true, CreatesTicket: true, outcomes);

    private static TemplateDraft Draft(DateOnly effectiveFrom, string name = "Technology Division · Hanoi", params TemplateStepDraft[] steps) =>
        new(name, "Engineering", 31, "Hanoi", "Probation", effectiveFrom,
            steps.Length > 0 ? steps : [Step("Sign probation contract", outcomes: "Signed contract"), Step("Receive laptop")]);

    private static OnboardingTemplate NewTemplate(DateOnly effectiveFrom)
    {
        var created = OnboardingTemplate.Create(Draft(effectiveFrom), actorId: 7, Now);
        Assert.True(created.IsSuccess);
        return created.Value;
    }

    [Fact]
    public void Create_starts_at_version_one_and_copies_steps_and_outcomes_in_order()
    {
        var template = NewTemplate(new DateOnly(2026, 10, 1));

        Assert.Equal(1, template.VersionNo);
        var version = template.LatestVersion;
        Assert.Equal(["Sign probation contract", "Receive laptop"], version.Steps.Select(s => s.Title));
        Assert.Equal("Signed contract", version.Steps[0].Outcomes.Single().Text);
    }

    [Fact]
    public void Create_returns_a_field_error_for_each_missing_value()
    {
        var draft = new TemplateDraft(" ", null, null, null, null, default, [Step("Receive laptop", department: null)]);

        var result = OnboardingTemplate.Create(draft, 7, Now);

        Assert.Equal(ErrorCodes.ValidationFailed, result.ErrorCode);
        Assert.Equal(["name", "effectiveFrom", "steps[0].defaultDepartmentId"], result.Errors.Select(e => e.Target));
    }

    [Fact]
    public void AddVersion_keeps_earlier_versions_unchanged()
    {
        var template = NewTemplate(new DateOnly(2026, 10, 1));
        var first = template.LatestVersion;

        var added = template.AddVersion(Draft(new DateOnly(2026, 12, 1), steps: [Step("Orientation")]), 7, Now);

        Assert.True(added.IsSuccess);
        Assert.Equal(2, template.VersionNo);
        Assert.Equal(new DateOnly(2026, 12, 1), template.EffectiveFrom);
        Assert.Equal(2, first.Steps.Count);
        Assert.Single(added.Value.Steps);
    }

    [Fact]
    public void AddVersion_rejects_a_second_version_with_the_same_effective_date()
    {
        var template = NewTemplate(new DateOnly(2026, 10, 1));

        var added = template.AddVersion(Draft(new DateOnly(2026, 10, 1)), 7, Now);

        Assert.Equal(ErrorCodes.BusinessConflict, added.ErrorCode);
        Assert.Equal(1, template.VersionNo);
    }

    [Theory]
    [InlineData("2026-09-30", null)]
    [InlineData("2026-10-01", 1)]
    [InlineData("2026-11-30", 1)]
    [InlineData("2026-12-01", 2)]
    public void EffectiveOn_picks_the_latest_version_in_force_on_the_date(string date, int? expectedVersion)
    {
        var template = NewTemplate(new DateOnly(2026, 10, 1));
        template.AddVersion(Draft(new DateOnly(2026, 12, 1)), 7, Now);

        var version = template.EffectiveOn(DateOnly.Parse(date));

        Assert.Equal(expectedVersion, version?.VersionNo);
    }

    [Fact]
    public void ApplyTemplate_copies_steps_into_a_draft_process_and_records_the_version()
    {
        var template = NewTemplate(new DateOnly(2026, 10, 1));
        var process = OnboardingProcess.Create("PRC-2611-001", "Batch 01/12/2026", ProcessType.Batch,
            new DateOnly(2026, 12, 1), Today, 7, Now).Value;

        var applied = process.ApplyTemplate(12, template.LatestVersion, Schedule, 7, Now);

        Assert.True(applied.IsSuccess);
        Assert.Equal(12, process.TemplateId);
        Assert.Equal(1, process.TemplateVersionNo);
        Assert.Equal(["Sign probation contract", "Receive laptop"], process.ActiveSteps.Select(s => s.Title));
        Assert.All(process.ActiveSteps, s => Assert.Null(s.Location));
    }

    [Fact]
    public void ApplyTemplate_is_refused_once_the_process_has_steps()
    {
        var template = NewTemplate(new DateOnly(2026, 10, 1));
        var process = OnboardingProcess.Create("PRC-2611-001", "Batch 01/12/2026", ProcessType.Batch,
            new DateOnly(2026, 12, 1), Today, 7, Now).Value;
        process.ApplyTemplate(12, template.LatestVersion, Schedule, 7, Now);

        var again = process.ApplyTemplate(12, template.LatestVersion, Schedule, 7, Now);

        Assert.Equal(ErrorCodes.BusinessConflict, again.ErrorCode);
        Assert.Equal(2, process.ActiveSteps.Count);
    }
}
