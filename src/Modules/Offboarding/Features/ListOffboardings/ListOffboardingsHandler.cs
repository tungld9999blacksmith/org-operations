namespace HRM.Offboarding.Features.ListOffboardings;

internal sealed class ListOffboardingsHandler(
    IOffboardingRepository processes, NameBookFactory names, ICurrentUser user, IClock clock, OffboardingSchedule schedule)
    : IRequestHandler<ListOffboardingsQuery, Result<CasePageResponse>>
{
    public async Task<Result<CasePageResponse>> Handle(ListOffboardingsQuery request, CancellationToken cancellationToken)
    {
        if (!user.IsInRole(OffboardingRoles.OfbHr))
        {
            return Fail.Denied<CasePageResponse>("Only HR can list offboarding cases.");
        }

        var now = clock.UtcNow;
        var (items, total) = await processes.SearchAsync(new OffboardingSearch(
            ApiNames.TryParse<OffboardingStatus>(request.Status, out var status) ? status : null,
            ApiNames.TryParse<TimeStatus>(request.TimeStatus, out var timeStatus) ? timeStatus : null,
            now, schedule.DueSoonWindow, request.Page, request.PageSize), cancellationToken);
        var book = await names.ForAsync(items, [], cancellationToken);
        return Result.Success(new CasePageResponse(
            items.Select(p => new ProcessMapper(p, book, schedule, now).Summary()).ToList(), PageMeta.Of(request.Page, request.PageSize, total)));
    }
}
