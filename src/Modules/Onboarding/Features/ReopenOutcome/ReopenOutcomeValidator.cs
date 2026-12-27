using HRM.Onboarding.Common.Validation;

namespace HRM.Onboarding.Features.ReopenOutcome;

internal sealed class ReopenOutcomeValidator : AbstractValidator<ReopenOutcomeCommand>
{
    public ReopenOutcomeValidator() => RuleFor(x => x.Reason).Reason();
}
