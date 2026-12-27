namespace HRM.TicketManagement.Features.PostTicketProgress;

internal sealed class PostTicketProgressValidator : AbstractValidator<PostTicketProgressCommand>
{
    public PostTicketProgressValidator() =>
        RuleFor(x => x.Text)
            .NotEmpty().WithMessage("Enter the progress note.")
            .MaximumLength(2000).WithMessage("The progress note can have at most 2000 characters.");
}
