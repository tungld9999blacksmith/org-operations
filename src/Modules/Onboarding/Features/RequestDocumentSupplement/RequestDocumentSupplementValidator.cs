using HRM.Onboarding.Common.Validation;

namespace HRM.Onboarding.Features.RequestDocumentSupplement;

internal sealed class RequestDocumentSupplementValidator : AbstractValidator<RequestDocumentSupplementCommand>
{
    public RequestDocumentSupplementValidator() => RuleFor(x => x.Reason).Reason();
}
