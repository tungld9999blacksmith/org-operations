using HRM.Offboarding.Common;
using HRM.Offboarding.Domain;
using HRM.Offboarding.Domain.Records;
using HRM.SharedKernel;
using HRM.TicketManagement.Interfaces;
using HRM.UnitTests.Common;
using static HRM.UnitTests.Offboarding.OffboardingData;

namespace HRM.UnitTests.Offboarding;

public sealed class OffboardingProcessTests
{
    [Fact] // BR-OFB-19
    public void Publish_reports_every_problem()
    {
        var process = Case(lastDay: Today.AddDays(10), leavers: Draft(managerId: null));
        process.AddStep(new StepDraft("No place", OffboardingPhase.Lwd, 0), Schedule, Hr, Now);

        var result = process.Publish(Hr, Now);

        Assert.Equal(ErrorCodes.PublishValidationFailed, result.ErrorCode);
        Assert.Equal(3, result.Errors.Count);
        Assert.False(process.IsPublished);
    }

    [Fact]
    public void Single_case_has_one_leaver()
    {
        var process = Case();
        Assert.Equal(ErrorCodes.BusinessConflict, process.AddLeavers([Draft(999)], Hr, Now).ErrorCode);
    }

    [Fact] // AC-UC-OFB-15
    public void Changing_the_last_day_moves_every_deadline()
    {
        var process = Published();
        var later = LastDay.AddDays(7);

        Assert.True(process.ChangeLastWorkingDay(later, false, Today, Schedule, Hr, Now, out var moved).IsSuccess);

        Assert.True(moved);
        Assert.Equal(Schedule.PaymentDue(later), process.PaymentDueDate);
        Assert.Equal(Schedule.Due(later, -1), process.Steps.Single().DueAt);
    }

    [Fact]
    public void An_earlier_last_day_needs_an_agreement()
    {
        var process = Published();
        var early = Today.AddDays(5);
        Assert.Equal(ErrorCodes.NoticePeriodNotMet, process.ChangeLastWorkingDay(early, false, Today, Schedule, Hr, Now, out _).ErrorCode);
        Assert.Equal(LastDay, process.LastWorkingDay);
        Assert.True(process.ChangeLastWorkingDay(early, true, Today, Schedule, Hr, Now, out _).IsSuccess);
    }

    [Fact]
    public void The_last_day_is_fixed_once_it_has_passed_even_before_the_job_ran()
    {
        var process = Published();
        var result = process.ChangeLastWorkingDay(LastDay.AddDays(30), true, LastDay.AddDays(1), Schedule, Hr, Now, out _);
        Assert.Equal((OffboardingStatus.Running, ErrorCodes.BusinessConflict), (process.Status, result.ErrorCode));
    }

    [Fact]
    public void Settlement_starts_the_day_after_the_last_day()
    {
        var process = Published();
        Assert.False(process.AwaitSettlement(LastDay, 0, Now));
        Assert.True(process.AwaitSettlement(LastDay.AddDays(1), 0, Now));
        Assert.Equal(OffboardingStatus.AwaitingSettlement, process.Status);
    }

    [Fact] // BR-OFB-15
    public void Close_needs_everything_or_a_follow_up_owner()
    {
        var process = Published();
        Error[] missing = [new("BR-OFB-15", "Something")];

        Assert.Equal(ErrorCodes.BusinessConflict, process.Close([], false, null, null, LastDay.AddDays(-1), Hr, Now).ErrorCode);
        Assert.Equal(ErrorCodes.CloseConditionsNotMet, process.Close(missing, false, null, null, LastDay, Hr, Now).ErrorCode);
        Assert.Equal(ErrorCodes.ValidationFailed, process.Close(missing, true, null, null, LastDay, Hr, Now).ErrorCode);
        Assert.True(process.Close(missing, true, 2, "Follow up", LastDay, Hr, Now).IsSuccess);
        Assert.Equal((OffboardingStatus.ClosedWithOutstanding, 2L), (process.Status, process.OutstandingOwnerId));
        Assert.True(process.AcceptsWork);
    }

    [Fact]
    public void A_complete_case_closes_without_outstanding_items()
    {
        var process = Published();
        Assert.True(process.Close([], true, 2, null, LastDay, Hr, Now).IsSuccess);
        Assert.Equal(OffboardingStatus.Closed, process.Status);
        Assert.Null(process.OutstandingOwnerId);
        Assert.False(process.AcceptsWork);
    }

    [Fact] // BR-OFB-04
    public void Removing_the_last_leaver_cancels_the_case()
    {
        var process = Published(leavers: [Draft(), Draft(312)]);
        Assert.True(process.RemoveLeaver(process.Leavers.First(), Hr, Now).IsSuccess);
        Assert.Equal(OffboardingStatus.Running, process.Status);
        Assert.True(process.RemoveLeaver(process.CurrentLeavers.Single(), Hr, Now).IsSuccess);
        Assert.Equal(OffboardingStatus.Cancelled, process.Status);
        Assert.False(process.IsPublished);
    }

    [Fact]
    public void A_leaver_outcome_closes_when_every_leaver_did_it()
    {
        var process = Published(leavers: [Draft(), Draft(312)]);
        var step = process.Steps.Single();
        var outcome = step.Outcomes.Single();
        var leavers = process.Leavers.ToList();

        Assert.True(process.CompleteOutcome(step, outcome, leavers[0], null, false, Employee, OffboardingRoles.Leaver, Now).IsSuccess);
        Assert.False(outcome.IsDone);
        Assert.Equal(ErrorCodes.BusinessConflict,
            process.CompleteOutcome(step, outcome, leavers[0], null, false, Employee, OffboardingRoles.Leaver, Now).ErrorCode);
        Assert.True(process.CompleteOutcome(step, outcome, leavers[1], null, false, 312, OffboardingRoles.Leaver, Now).IsSuccess);
        Assert.True(outcome.IsDone);
        Assert.NotNull(step.CompletedAt);
    }

    [Fact]
    public void Only_a_company_decision_locks_at_once()
    {
        Assert.True(Case(ResignationReason.Abandonment).LocksAtOnce);
        Assert.True(Case(ResignationReason.CompanyTermination).LocksAtOnce);
        Assert.False(Case().LocksAtOnce);
    }

    [Fact] // BR-OFB-15
    public void Checklist_names_records_and_open_recovery_tickets()
    {
        var process = Case();
        var step = process.AddStep(1, StepPurpose.AccountLock);
        process.Publish(Hr, Now);
        var leaver = process.Leavers.Single();
        var ticket = new TicketSummary(9, "TKT-9", "Lock", TicketStatus.Accepted, TicketKind.Task, StepTickets.StepModule, step.Id, 1, "P", null, It, null,
            Now, null, [leaver.Id]);

        var missing = CloseChecklist.Missing(process, [], [new AccessRevocation(leaver, "Email", null, null, Now)], [Clearance(leaver)], [], [], [ticket]);

        // Handover, account, clearance, settlement, two documents, ticket.
        Assert.Equal(7, missing.Count);
        Assert.Contains(missing, e => e.Target == "ticket:9");
        Assert.All(missing, e => Assert.Equal("BR-OFB-15", e.Code));
    }
}
