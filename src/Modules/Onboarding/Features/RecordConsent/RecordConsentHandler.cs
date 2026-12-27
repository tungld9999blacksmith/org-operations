using HRM.Onboarding.Interfaces;
using Microsoft.Extensions.Options;

namespace HRM.Onboarding.Features.RecordConsent;

internal sealed class RecordConsentHandler(
    CaseAccess access, ICaseRecordRepository records, IOptions<OnboardingOptions> options, IAuditLog audit, IUnitOfWork unitOfWork,
    ICurrentUser user, IClock clock)
    : IRequestHandler<RecordConsentCommand, Result<ConsentResponse>>
{
    public async Task<Result<ConsentResponse>> Handle(RecordConsentCommand request, CancellationToken cancellationToken)
    {
        var own = await access.LoadOwnAsync(cancellationToken);
        if (own.IsFailure)
        {
            return OnboardingErrors.Forward<ConsentResponse>(own);
        }

        if (!request.Agreed)
        {
            return Fail.Invalid<ConsentResponse>("Agree to the data processing to continue. You can also hand in your documents to HR.", "agreed");
        }

        if (request.PolicyVersion != options.Value.ConsentPolicyVersion)
        {
            return Fail.Invalid<ConsentResponse>("The notice has changed. Reload the page and read the current version.", "policyVersion");
        }

        var caseId = own.Value.Case.Id;
        var consent = await records.FindConsentAsync(caseId, request.PolicyVersion, cancellationToken);
        if (consent is null)
        {
            consent = new DataConsent(caseId, request.PolicyVersion, user.UserId, clock.UtcNow);
            records.Add(consent);
            audit.Add("CONSENT_RECORDED", "case", caseId, request.PolicyVersion);
            await unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return Result<ConsentResponse>.Success(new ConsentResponse(consent.Id, consent.PolicyVersion, consent.AgreedAt));
    }
}
