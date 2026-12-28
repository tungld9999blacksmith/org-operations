using HRM.Offboarding.Interfaces;
using Microsoft.Extensions.Options;

namespace HRM.Offboarding.Features.GetExitInterviewReport;

internal sealed class GetExitInterviewReportHandler(
    IRecordRepository records, ICurrentUser user, IClock clock, OffboardingSchedule schedule, IOptions<OffboardingOptions> options)
    : IRequestHandler<GetExitInterviewReportQuery, Result<ExitReportResponse>>
{
    public async Task<Result<ExitReportResponse>> Handle(GetExitInterviewReportQuery request, CancellationToken cancellationToken)
    {
        if (!user.IsInRole(OffboardingRoles.OfbHr))
        {
            return Fail.Denied<ExitReportResponse>("Only HR can view the exit-interview report.");
        }

        if (ReportPeriod.Parse(request.Period, schedule.LocalDate(clock.UtcNow)) is not { } period)
        {
            return Fail.Invalid<ExitReportResponse>("Use a year, a quarter or a month, for example 2026, 2026-Q4 or 2026-12.", "period");
        }

        var interviews = await records.ListExitInterviewsAsync(
            schedule.At(period.Start, TimeOnly.MinValue), schedule.At(period.End, TimeOnly.MinValue), cancellationToken);
        var groups = ExitReportBuilder.Build(
            interviews.Where(i => i.Result == ExitInterviewResult.Done).Select(i => (i.GroupName, (IReadOnlyList<string>)i.ReasonCodes)).ToList(),
            options.Value.ExitReportMinimumGroup);
        return Result.Success(new ExitReportResponse(
            period.Text, groups.Select(g => new ExitReportGroupResponse(g.Group, g.Count, g.TopReasons)).ToList()));
    }
}
