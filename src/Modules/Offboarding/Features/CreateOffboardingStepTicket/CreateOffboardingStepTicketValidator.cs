namespace HRM.Offboarding.Features.CreateOffboardingStepTicket;

internal sealed class CreateOffboardingStepTicketValidator : AbstractValidator<CreateOffboardingStepTicketCommand>
{
    public CreateOffboardingStepTicketValidator()
    {
        RuleFor(x => x.Body.Recipient).NotNull().WithMessage("Select who gets the ticket.").OverridePropertyName("recipient");
        RuleFor(x => x.Body.Title).NotEmpty().WithMessage("Enter the ticket title.")
            .MaximumLength(200).WithMessage("The title can have at most 200 characters.").OverridePropertyName("title");
        RuleFor(x => x.Body.Description).NotEmpty().WithMessage("Enter the ticket description.")
            .MaximumLength(8000).WithMessage("The description can have at most 8000 characters.").OverridePropertyName("description");

        // The shared AI endpoint does not create suggestions for offboarding yet, so no ID can be valid.
        RuleFor(x => x.Body.AiSuggestionId).Null().WithMessage("The AI suggestion does not belong to this case.").OverridePropertyName("aiSuggestionId");
        When(x => x.Body.SendEmail == true, () =>
        {
            RuleFor(x => x.Body.Email).NotNull().WithMessage("Enter the email to send.").OverridePropertyName("email");
            When(x => x.Body.Email is not null, () =>
            {
                RuleFor(x => x.Body.Email!.To).NotEmpty().WithMessage("Enter at least one recipient.")
                    .Must(to => to is null || to.Count <= 20).WithMessage("Enter at most 20 recipients.").OverridePropertyName("email.to");
                RuleForEach(x => x.Body.Email!.To).NotEmpty().EmailAddress().WithMessage("The email format is not valid.").OverridePropertyName("email.to");
                RuleFor(x => x.Body.Email!.Subject).NotEmpty().WithMessage("Enter the email subject.")
                    .MaximumLength(200).WithMessage("The subject can have at most 200 characters.").OverridePropertyName("email.subject");
                RuleFor(x => x.Body.Email!.Body).NotEmpty().WithMessage("Enter the email text.")
                    .MaximumLength(20_000).WithMessage("The email text can have at most 20000 characters.").OverridePropertyName("email.body");
            });
        });
    }
}
