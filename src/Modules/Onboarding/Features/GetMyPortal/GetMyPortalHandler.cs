namespace HRM.Onboarding.Features.GetMyPortal;

internal sealed class GetMyPortalHandler(CaseAccess access, PortalHome home) : IRequestHandler<GetMyPortalQuery, Result<PortalHomeResponse>>
{
    public async Task<Result<PortalHomeResponse>> Handle(GetMyPortalQuery request, CancellationToken cancellationToken)
    {
        var own = await access.LoadOwnAsync(cancellationToken);
        return own.IsFailure
            ? OnboardingErrors.Forward<PortalHomeResponse>(own)
            : Result<PortalHomeResponse>.Success(await home.BuildAsync(own.Value, cancellationToken));
    }
}
