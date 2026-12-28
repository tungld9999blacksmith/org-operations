namespace HRM.Offboarding.Features.RespondHandoverItem;

internal sealed class RespondHandoverItemValidator : AbstractValidator<RespondHandoverItemCommand>
{
    public RespondHandoverItemValidator()
    {
        RuleFor(x => x.Body.Action).IsInEnum().WithMessage("Select confirm, question or return.").OverridePropertyName("action");
        RuleFor(x => x.Body.Text).NotEmpty().When(x => x.Body.Action != HandoverAction.Confirm)
            .WithMessage("Enter your question or what is missing.").OverridePropertyName("text");
        RuleFor(x => x.Body.Text).MaximumLength(HandoverItem.MaxResponseLength).WithMessage("The text can have at most 1000 characters.")
            .OverridePropertyName("text");
    }
}
