namespace HRM.Offboarding.Features.RequestMailForwarding;

internal sealed class RequestMailForwardingValidator : AbstractValidator<RequestMailForwardingCommand>
{
    public RequestMailForwardingValidator() =>
        RuleFor(x => x.Body.ForwardTo).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Body.ForwardTo))
            .WithMessage("The email format is not valid.").OverridePropertyName("forwardTo");
}
