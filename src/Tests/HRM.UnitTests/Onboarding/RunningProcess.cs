using HRM.Onboarding.Domain;
using HRM.Onboarding.Interfaces;
using HRM.UnitTests.Common;

namespace HRM.UnitTests.Onboarding;

/// <summary>A published process with IDs: people 11, 12…, one "before" step 21 and one day 1 step 22.</summary>
internal static class RunningProcess
{
    public static readonly WorkSchedule Schedule = WorkSchedule.From(new OnboardingOptions());
    public static readonly DateOnly Start = new(2026, 12, 1);
    public static readonly DateTimeOffset Now = new(2026, 11, 23, 2, 0, 0, TimeSpan.Zero);

    public static OnboardingProcess With(params string[] names)
    {
        var process = OnboardingProcess.Create("PRC-2611-001", "Batch 01/12/2026", ProcessType.Batch, Start, new DateOnly(2026, 11, 23), 7, Now).Value;
        process.AddPeople(names.Select(n => new PersonDraft(n, null, "Software Engineer", 31, ManagerId: 40, PersonSource.Manual)).ToList(), 7, Now);
        foreach (var (person, index) in process.People.Select((p, i) => (p, i)))
        {
            person.WithId(11 + index);
        }

        AddStep("Prepare laptop", StepPhase.Before, -2, 21);
        AddStep("Receive laptop", StepPhase.Day1, 0, 22);
        Assert.True(process.Publish(Schedule, 7, Now).IsSuccess);
        foreach (var (onboardingCase, index) in process.Cases.Select((c, i) => (c, i)))
        {
            onboardingCase.WithId(51 + index);
        }

        return process;

        void AddStep(string title, StepPhase phase, int offset, long id) =>
            process.AddStep(new StepDraft(title, phase, offset, new TimeOnly(9, 0), new TimeOnly(10, 0), false, "Floor 5", null), Schedule, 7, Now)
                .Value.WithId(id);
    }
}
