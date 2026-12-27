namespace HRM.Onboarding.Features.CreateStepTicket;

internal sealed class CreateStepTicketValidator : AbstractValidator<CreateStepTicketCommand>
{
    public CreateStepTicketValidator()
    {
        RuleFor(x => x.Ticket.Title).NotEmpty().WithMessage("Enter the ticket title.")
            .MaximumLength(200).WithMessage("The title can have at most 200 characters.").OverridePropertyName("title");
        RuleFor(x => x.Ticket.Description).NotEmpty().WithMessage("Enter the ticket description.")
            .MaximumLength(8000).WithMessage("The description can have at most 8000 characters.").OverridePropertyName("description");

        When(x => x.Ticket.SendEmail == true, () =>
        {
            RuleFor(x => x.Ticket.Email).NotNull().WithMessage("Enter the email to send.").OverridePropertyName("email");
            RuleFor(x => x.Ticket.Email!.To).NotEmpty().WithMessage("Enter at least one recipient.")
                .OverridePropertyName("email.to").When(x => x.Ticket.Email is not null);
            RuleForEach(x => x.Ticket.Email!.To).EmailAddress().WithMessage("The email format is not valid.")
                .OverridePropertyName("email.to").When(x => x.Ticket.Email?.To is not null);
            RuleForEach(x => x.Ticket.Email!.Cc).EmailAddress().WithMessage("The email format is not valid.")
                .OverridePropertyName("email.cc").When(x => x.Ticket.Email?.Cc is not null);
            RuleFor(x => x.Ticket.Email!.Subject).NotEmpty().WithMessage("Enter the email subject.")
                .MaximumLength(OnboardingMail.MaxSubjectLength).WithMessage("The subject can have at most 200 characters.")
                .OverridePropertyName("email.subject").When(x => x.Ticket.Email is not null);
            RuleFor(x => x.Ticket.Email!.Body).NotEmpty().WithMessage("Enter the email text.")
                .MaximumLength(OnboardingMail.MaxBodyLength).WithMessage("The email text can have at most 20000 characters.")
                .OverridePropertyName("email.body").When(x => x.Ticket.Email is not null);
        });
    }
}
