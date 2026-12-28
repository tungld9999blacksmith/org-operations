namespace HRM.Offboarding.Features.CalculateEarliestLastWorkingDay;

internal sealed class CalculateEarliestLastWorkingDayHandler(
    IEmploymentRecords employments, ICurrentUser user, IClock clock, OffboardingSchedule schedule)
    : IRequestHandler<CalculateEarliestLastWorkingDayQuery, Result<EarliestLwdResponse>>
{
    public async Task<Result<EarliestLwdResponse>> Handle(CalculateEarliestLastWorkingDayQuery request, CancellationToken cancellationToken)
    {
        var isHr = user.IsInRole(OffboardingRoles.OfbHr);
        var employment = await employments.FindAsync(request.EmployeeId, cancellationToken);
        var isSelf = user.IsInRole(OffboardingRoles.Leaver) && request.EmployeeId == user.UserId;
        var isManager = user.IsInRole(OffboardingRoles.LineManager) && employment?.ManagerId == user.UserId;
        if (!isHr && !isSelf && !isManager)
        {
            return Fail.Denied<EarliestLwdResponse>("You can calculate this for yourself or for your team only.");
        }

        if (employment is null)
        {
            return Fail.NotFound<EarliestLwdResponse>("Employment record", request.EmployeeId);
        }

        var notice = NoticePeriod.For(employment.ContractType);
        var earliest = notice.EarliestFrom(schedule.LocalDate(clock.UtcNow));
        return Result.Success(new EarliestLwdResponse(
            employment.ContractType, notice.Days, notice.Unit, earliest, request.DesiredDate is { } desired ? desired >= earliest : null, notice.Rule));
    }
}
