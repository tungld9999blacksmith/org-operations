namespace HRM.Onboarding.Features.GetCase;

internal sealed class GetCaseHandler(CaseAccess access, CaseDetails details) : IRequestHandler<GetCaseQuery, Result<CaseDetailResponse>>
{
    public async Task<Result<CaseDetailResponse>> Handle(GetCaseQuery request, CancellationToken cancellationToken)
    {
        var context = await access.LoadAsync(request.CaseId, cancellationToken);
        return context.IsFailure
            ? OnboardingErrors.Forward<CaseDetailResponse>(context)
            : Result<CaseDetailResponse>.Success(await details.BuildAsync(context.Value, cancellationToken));
    }
}
