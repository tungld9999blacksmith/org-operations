using HRM.Offboarding.Common;
using HRM.Offboarding.Domain;
using HRM.Offboarding.Domain.Resignations;
using HRM.Organization.Interfaces;
using HRM.SharedKernel;
using static HRM.UnitTests.Offboarding.OffboardingData;

namespace HRM.UnitTests.Offboarding;

public sealed class NoticeAndScheduleTests
{
    [Theory] // BR-OFB-01, BR-OFB-02
    [InlineData("Indefinite", "2027-01-15")]
    [InlineData("Fixed12To36", "2026-12-31")]
    [InlineData("Under12Months", "2026-12-04")]
    [InlineData("Probation", "2026-12-01")]
    public void Earliest_last_working_day_follows_the_contract(string contract, string expected) =>
        Assert.Equal(DateOnly.Parse(expected), NoticePeriod.For(Enum.Parse<ContractType>(contract)).EarliestFrom(Today));

    [Fact]
    public void Working_day_notice_skips_the_weekend() =>
        Assert.Equal(new DateOnly(2026, 12, 9), NoticePeriod.For(ContractType.Under12Months).EarliestFrom(new DateOnly(2026, 12, 4)));

    [Fact]
    public void Notice_applies_to_a_resignation_only()
    {
        Assert.Equal(Today, NoticePeriod.Earliest(ContractType.Indefinite, ResignationReason.MutualAgreement, Today));
        Assert.Equal(Today.AddDays(45), NoticePeriod.Earliest(ContractType.Indefinite, ResignationReason.Resignation, Today));
    }

    [Fact] // BR-OFB-10
    public void Payment_is_due_14_working_days_after_the_last_day() => Assert.Equal(new DateOnly(2027, 2, 11), Schedule.PaymentDue(LastDay));

    [Fact] // BR-OFB-06: 23:59 in Ho Chi Minh City
    public void Accounts_lock_at_the_end_of_the_last_day() =>
        Assert.Equal(new DateTimeOffset(2027, 1, 22, 16, 59, 0, TimeSpan.Zero), Schedule.LockAt(LastDay));

    [Theory]
    [InlineData("2026-12-01", "2026-12-04", 3)]
    [InlineData("2026-12-04", "2026-12-07", 1)]
    [InlineData("2026-12-07", "2026-12-04", -1)]
    public void Working_days_between(string from, string to, int expected) =>
        Assert.Equal(expected, OffboardingSchedule.WorkingDaysBetween(DateOnly.Parse(from), DateOnly.Parse(to)));

    [Theory]
    [InlineData("2026", "2026-01-01", "2027-01-01")]
    [InlineData("2026-Q4", "2026-10-01", "2027-01-01")]
    [InlineData("2026-02", "2026-02-01", "2026-03-01")]
    [InlineData(null, "2026-01-01", "2027-01-01")]
    public void Report_period(string? text, string start, string end)
    {
        var period = ReportPeriod.Parse(text, Today)!;
        Assert.Equal((DateOnly.Parse(start), DateOnly.Parse(end)), (period.Start, period.End));
    }

    [Theory]
    [InlineData("2026-Q5")]
    [InlineData("2026-13")]
    [InlineData("26")]
    [InlineData("2026\n")]
    public void Wrong_report_period(string text) => Assert.Null(ReportPeriod.Parse(text, Today));

    private static ResignationRequest Request(DateOnly desired, long createdBy = Employee) => new(
        new ResignationDraft(Employee, ResignationReason.Resignation, ContractType.Indefinite, Manager, 300, Today, desired, false, null, null), createdBy, Now);

    [Fact]
    public void Approval_goes_manager_then_head_then_hr()
    {
        var request = Request(LastDay);
        Assert.False(request.CanDecide(Hr, _ => true));
        Assert.True(request.CanDecide(Manager, _ => true));
        Assert.True(request.Decide(true, null, null, Today, Manager, Now).IsSuccess);
        Assert.True(request.CanDecide(300, _ => true));
        Assert.True(request.Decide(true, null, null, Today, 300, Now).IsSuccess);
        Assert.Equal(ApprovalRole.OfbHr, request.CurrentStep!.Role);
        Assert.True(request.Decide(true, null, null, Today, Hr, Now).IsSuccess);
        Assert.Equal((ResignationStatus.Approved, LastDay), (request.Status, request.ApprovedLwd));
        Assert.Equal(ErrorCodes.BusinessConflict, request.Decide(true, null, null, Today, Hr, Now).ErrorCode);
    }

    [Fact] // BR-OFB-03
    public void Nobody_decides_a_request_they_submitted()
    {
        var request = Request(LastDay, createdBy: Manager);
        Assert.False(request.CanDecide(Manager, _ => true));
        Assert.False(request.CanDecide(Employee, _ => true));
    }

    [Fact]
    public void A_rejection_needs_a_reason() =>
        Assert.Equal(ErrorCodes.ValidationFailed, Request(LastDay).Decide(false, null, " ", Today, Manager, Now).ErrorCode);

    [Fact] // BR-OFB-04
    public void Withdrawal_ends_on_the_last_working_day()
    {
        var request = Request(LastDay);
        foreach (var id in new[] { Manager, 300, Hr })
        {
            request.Decide(true, null, null, Today, id, Now);
        }

        Assert.Equal(ErrorCodes.BusinessConflict, request.Withdraw("Stay", null, LastDay).ErrorCode);
        Assert.True(request.Withdraw("Stay", null, LastDay.AddDays(-1)).IsSuccess);
        Assert.Equal(ErrorCodes.BusinessConflict, request.Withdraw("Stay", null, Today).ErrorCode);
    }
}
