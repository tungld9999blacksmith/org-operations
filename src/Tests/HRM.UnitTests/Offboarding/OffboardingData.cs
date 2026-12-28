using HRM.Offboarding.Common;
using HRM.Offboarding.Domain;
using HRM.Offboarding.Domain.Records;
using HRM.Offboarding.Interfaces;
using HRM.Organization.Interfaces;
using HRM.UnitTests.Common;

namespace HRM.UnitTests.Offboarding;

/// <summary>Builders shared by the offboarding tests. The case starts on Tuesday 1 December 2026.</summary>
internal static class OffboardingData
{
    public const long Hr = 1;
    public const long Manager = 310;
    public const long Employee = 311;
    public const long Receiver = 312;
    public const long It = 20;

    public static readonly DateOnly Today = new(2026, 12, 1);
    public static readonly DateTimeOffset Now = new(2026, 12, 1, 3, 0, 0, TimeSpan.Zero);
    public static readonly OffboardingSchedule Schedule = OffboardingSchedule.From(new OffboardingOptions());

    /// <summary>Friday.</summary>
    public static readonly DateOnly LastDay = new(2027, 1, 22);

    public static LeaverDraft Draft(long employeeId = Employee, ContractType contract = ContractType.Indefinite, long? managerId = Manager) => new(
        new EmployeeInfo(employeeId, $"Employee {employeeId}", $"e{employeeId}@example.com", "Engineer", 31, "Technology", "TECH", false),
        contract, managerId, Today, LeaverSource.Manual);

    public static OffboardingProcess Case(
        ResignationReason reason = ResignationReason.Resignation, DateOnly? lastDay = null, params LeaverDraft[] leavers)
    {
        var drafts = leavers.Length == 0 ? [Draft()] : leavers;
        var process = OffboardingProcess.Create(
            "OFB-2026-001", "Departure", drafts.Length > 1 ? OffboardingType.Batch : OffboardingType.Single, reason, lastDay ?? LastDay, 1, Schedule, Hr, Now)
            .WithId(1);
        Assert.True(process.AddLeavers(drafts, Hr, Now).IsSuccess);
        var id = 100;
        foreach (var leaver in process.Leavers)
        {
            leaver.WithId(id++);
        }

        return process;
    }

    public static OffboardingStep AddStep(this OffboardingProcess process, long id, StepPurpose purpose = StepPurpose.General, params OutcomeDraft[] outcomes)
    {
        var step = process.AddStep(new StepDraft($"Step {id}", OffboardingPhase.BeforeLwd, -1, Location: "Office", Purpose: purpose, Outcomes: outcomes),
            Schedule, Hr, Now).Value.WithId(id);
        var outcomeId = id * 10;
        foreach (var outcome in step.Outcomes)
        {
            outcome.WithId(outcomeId++);
        }

        return step;
    }

    public static OffboardingProcess Published(ResignationReason reason = ResignationReason.Resignation, params LeaverDraft[] leavers)
    {
        var process = Case(reason, null, leavers);
        process.AddStep(1, outcomes: new OutcomeDraft("Prepare", OutcomeAssigneeType.Leaver, null));
        Assert.True(process.Publish(Hr, Now).IsSuccess);
        return process;
    }

    public static CaseViewer Viewer(
        long userId, bool hr = false, bool cb = false, Leaver? self = null, long[]? team = null, bool receives = false, long? department = null,
        bool lead = false, bool ticket = false) =>
        new(userId, hr, cb, self, (team ?? []).ToHashSet(), receives, department, lead, ticket);

    public static Clearance Clearance(Leaver leaver, DateTimeOffset? due = null) => new(leaver, 25, due ?? Now.AddDays(1));
}
