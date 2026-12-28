namespace HRM.Offboarding.Features.ListHandoverItems;

internal sealed class ListHandoverItemsHandler(CaseScope scope, HandoverLists lists)
    : IRequestHandler<ListHandoverItemsQuery, Result<HandoverListResponse>>
{
    private static readonly string[] Roles = [OffboardingRoles.OfbHr, OffboardingRoles.Leaver, OffboardingRoles.LineManager];

    public async Task<Result<HandoverListResponse>> Handle(ListHandoverItemsQuery request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadLeaverAsync(request.LeaverId, Roles, (v, l) => v.IsHr || HandoverLists.CanWrite(v, l), cancellationToken);
        return loaded.IsFailure
            ? Fail.Forward<HandoverListResponse>(loaded)
            : Result.Success(await lists.ToResponseAsync(loaded.Value.Leaver, cancellationToken));
    }
}
