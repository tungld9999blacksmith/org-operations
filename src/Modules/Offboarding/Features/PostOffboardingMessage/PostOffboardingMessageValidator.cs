namespace HRM.Offboarding.Features.PostOffboardingMessage;

internal sealed class PostOffboardingMessageValidator : AbstractValidator<PostOffboardingMessageCommand>
{
    public PostOffboardingMessageValidator()
    {
        RuleFor(x => x.Body.Channel).IsInEnum().WithMessage("Select the channel.").OverridePropertyName("channel");
        RuleFor(x => x.Body.Text).NotEmpty().WithMessage("Enter the message.")
            .MaximumLength(CaseMessage.MaxLength).WithMessage("The message can have at most 2000 characters.").OverridePropertyName("text");
    }
}
