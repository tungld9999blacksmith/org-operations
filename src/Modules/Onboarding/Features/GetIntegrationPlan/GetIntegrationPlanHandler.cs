namespace HRM.Onboarding.Features.GetIntegrationPlan;

internal sealed class GetIntegrationPlanHandler(CaseAccess access, ICaseRecordRepository records, ICurrentUser user)
    : IRequestHandler<GetIntegrationPlanQuery, Result<IntegrationPlanBody>>
{
    private static readonly string[] Readers =
        [OnboardingRoles.OnbHr, OnboardingRoles.LineManager, OnboardingRoles.Buddy, OnboardingRoles.NewHire];

    public async Task<Result<IntegrationPlanBody>> Handle(GetIntegrationPlanQuery request, CancellationToken cancellationToken)
    {
        if (!Readers.Any(user.IsInRole))
        {
            return Fail.Denied<IntegrationPlanBody>("Your role cannot view integration plans.");
        }

        var context = await access.LoadAsync(request.CaseId, cancellationToken);
        return context.IsFailure
            ? OnboardingErrors.Forward<IntegrationPlanBody>(context)
            : Result<IntegrationPlanBody>.Success(
                IntegrationPlanBody.From((await records.ListPlansAsync([request.CaseId], cancellationToken)).FirstOrDefault()));
    }
}
