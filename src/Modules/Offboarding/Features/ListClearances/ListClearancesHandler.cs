namespace HRM.Offboarding.Features.ListClearances;

internal sealed class ListClearancesHandler(CaseScope scope, IRecordRepository records, ResponseBuilder responses)
    : IRequestHandler<ListClearancesQuery, Result<ClearanceListResponse>>
{
    private static readonly string[] Roles =
        [OffboardingRoles.OfbHr, OffboardingRoles.CbStaff, OffboardingRoles.SupportStaff, OffboardingRoles.SupportLead];

    public async Task<Result<ClearanceListResponse>> Handle(ListClearancesQuery request, CancellationToken cancellationToken)
    {
        // A leaver reads the clearances on the leaver page, after the settlement is locked.
        var loaded = await scope.LoadLeaverAsync(
            request.LeaverId, Roles, (v, l) => v.Self?.Id != l.Id && (v.IsHr || v.IsCb || v.Department is not null), cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<ClearanceListResponse>(loaded);
        }

        var (_, leaver, viewer) = loaded.Value;
        var items = await records.ListAsync<Clearance>([leaver.Id], cancellationToken);
        if (!viewer.IsHr && !viewer.IsCb)
        {
            items = items.Where(c => viewer.WorksFor(c.DepartmentId)).ToList();
            if (items.Count == 0)
            {
                return Fail.NotFound<ClearanceListResponse>("Leaver", request.LeaverId);
            }
        }

        var mapper = await responses.RecordsAsync(items.Select(i => i.RespondedBy), cancellationToken);
        return Result.Success(new ClearanceListResponse(items.Select(mapper.ToResponse).ToList()));
    }
}
