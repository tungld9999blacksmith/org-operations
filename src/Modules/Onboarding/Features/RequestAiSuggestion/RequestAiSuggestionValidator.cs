using HRM.Onboarding.Common.Ai;

namespace HRM.Onboarding.Features.RequestAiSuggestion;

internal sealed class RequestAiSuggestionValidator : AbstractValidator<RequestAiSuggestionCommand>
{
    public RequestAiSuggestionValidator()
    {
        RuleFor(x => x.Feature).Must(f => AiFeatures.Find(f) is not null).WithMessage("The AI feature is not known.");
        RuleFor(x => x.Prompt).MaximumLength(2000).WithMessage("The request can have at most 2000 characters.");
    }
}
