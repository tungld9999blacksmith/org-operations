namespace HRM.Onboarding.Features.PostTrackMessage;

internal sealed class PostTrackMessageValidator : AbstractValidator<PostTrackMessageCommand>
{
    public PostTrackMessageValidator()
    {
        RuleFor(x => x.Text).NotEmpty().WithMessage("Enter the message.")
            .MaximumLength(TrackMessage.MaxLength).WithMessage("The message can have at most 2000 characters.");
        RuleFor(x => x.ItemCode).MaximumLength(40).WithMessage("The item code can have at most 40 characters.");
    }
}
