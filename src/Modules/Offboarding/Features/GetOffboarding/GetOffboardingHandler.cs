namespace HRM.Offboarding.Features.GetOffboarding;

internal sealed class GetOffboardingHandler(CaseScope scope, ResponseBuilder responses)
    : IRequestHandler<GetOffboardingQuery, Result<CaseDetailResponse>>
{
    public async Task<Result<CaseDetailResponse>> Handle(GetOffboardingQuery request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadForHrAsync(request.CaseId, "view the whole case", cancellationToken);
        return loaded.IsFailure
            ? Fail.Forward<CaseDetailResponse>(loaded)
            : Result.Success(await responses.DetailAsync(loaded.Value, cancellationToken));
    }
}
