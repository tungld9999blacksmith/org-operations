namespace HRM.Offboarding.Features.GetResignationRequest;

internal sealed class GetResignationRequestHandler(IResignationRepository resignations, ResignationView view, ICurrentUser user)
    : IRequestHandler<GetResignationRequestQuery, Result<ResignationResponse>>
{
    private static readonly string[] Roles =
        [OffboardingRoles.Leaver, OffboardingRoles.LineManager, OffboardingRoles.Approver, OffboardingRoles.OfbHr];

    public async Task<Result<ResignationResponse>> Handle(GetResignationRequestQuery request, CancellationToken cancellationToken)
    {
        if (!Roles.Any(user.IsInRole))
        {
            return Fail.Denied<ResignationResponse>("Your role cannot view resignation requests.");
        }

        var resignation = await resignations.FindAsync(request.ResignationId, cancellationToken);
        var isSelf = resignation?.EmployeeId == user.UserId;
        var isApprover = resignation?.Approvals.Any(a => a.ApproverId == user.UserId) == true
                         && (user.IsInRole(OffboardingRoles.LineManager) || user.IsInRole(OffboardingRoles.Approver));
        if (resignation is null || !(isSelf || isApprover || user.IsInRole(OffboardingRoles.OfbHr)))
        {
            return Fail.NotFound<ResignationResponse>("Resignation request", request.ResignationId);
        }

        return Result.Success(await view.ToResponseAsync(resignation, withContext: !isSelf, cancellationToken));
    }
}
