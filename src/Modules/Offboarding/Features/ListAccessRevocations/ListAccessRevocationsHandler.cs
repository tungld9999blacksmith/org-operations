namespace HRM.Offboarding.Features.ListAccessRevocations;

internal sealed class ListAccessRevocationsHandler(
    CaseScope scope, IRecordRepository records, Departments departments, ResponseBuilder responses)
    : IRequestHandler<ListAccessRevocationsQuery, Result<AccessListResponse>>
{
    private static readonly string[] Roles = [OffboardingRoles.OfbHr, OffboardingRoles.SupportStaff, OffboardingRoles.SupportLead];

    public async Task<Result<AccessListResponse>> Handle(ListAccessRevocationsQuery request, CancellationToken cancellationToken)
    {
        var it = await departments.FindAsync(DepartmentCodes.InformationTechnology, cancellationToken);
        var loaded = await scope.LoadLeaverAsync(request.LeaverId, Roles,
            (v, l) => v.IsHr || (v.Self?.Id != l.Id && it is not null && v.WorksFor(it.Id)), cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<AccessListResponse>(loaded);
        }

        var items = await records.ListAsync<AccessRevocation>([loaded.Value.Leaver.Id], cancellationToken);
        var mapper = await responses.RecordsAsync(items.Select(i => i.DoneBy), cancellationToken);
        return Result.Success(new AccessListResponse(items.Select(mapper.ToResponse).ToList()));
    }
}
