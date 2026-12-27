using HRM.Onboarding.Interfaces;
using Microsoft.Extensions.Options;

namespace HRM.Onboarding.Features.AcknowledgePolicy;

internal sealed class AcknowledgePolicyHandler(
    CaseAccess access, ICaseRecordRepository records, PortalHome home, IOptions<OnboardingOptions> options, IAuditLog audit,
    IUnitOfWork unitOfWork, IClock clock)
    : IRequestHandler<AcknowledgePolicyCommand, Result<PortalHomeResponse>>
{
    public async Task<Result<PortalHomeResponse>> Handle(AcknowledgePolicyCommand request, CancellationToken cancellationToken)
    {
        var own = await access.LoadOwnAsync(cancellationToken);
        if (own.IsFailure)
        {
            return OnboardingErrors.Forward<PortalHomeResponse>(own);
        }

        if (options.Value.Policies.All(p => p.Id != request.PolicyId))
        {
            return Fail.NotFound<PortalHomeResponse>("Policy", request.PolicyId);
        }

        var caseId = own.Value.Case.Id;
        if ((await records.ListAcknowledgementsAsync([caseId], cancellationToken)).All(a => a.PolicyId != request.PolicyId))
        {
            records.Add(new PolicyAcknowledgement(caseId, request.PolicyId, clock.UtcNow));
            audit.Add("POLICY_ACKNOWLEDGED", "case", caseId, $"policy:{request.PolicyId}");
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Result<PortalHomeResponse>.Success(await home.BuildAsync(own.Value, cancellationToken));
    }
}
