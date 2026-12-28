namespace HRM.Offboarding.Features.ListReturnItems;

internal sealed class ListReturnItemsHandler(CaseScope scope, IRecordRepository records, ReturnViews views)
    : IRequestHandler<ListReturnItemsQuery, Result<ReturnListResponse>>
{
    private static readonly string[] Roles =
        [OffboardingRoles.OfbHr, OffboardingRoles.Leaver, OffboardingRoles.SupportStaff, OffboardingRoles.SupportLead];

    public async Task<Result<ReturnListResponse>> Handle(ListReturnItemsQuery request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadLeaverAsync(
            request.LeaverId, Roles, (v, l) => v.IsHr || v.Self?.Id == l.Id || v.Department is not null, cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<ReturnListResponse>(loaded);
        }

        var (process, leaver, viewer) = loaded.Value;
        var items = await records.ListAsync<ReturnItem>([leaver.Id], cancellationToken);
        if (!viewer.IsHr && viewer.Self?.Id != leaver.Id)
        {
            items = items.Where(i => viewer.WorksFor(i.DepartmentId)).ToList();
            if (items.Count == 0)
            {
                return Fail.NotFound<ReturnListResponse>("Leaver", request.LeaverId);
            }
        }

        return Result.Success(new ReturnListResponse(await views.ToResponsesAsync(process, items, cancellationToken)));
    }
}
