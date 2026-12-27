namespace HRM.Onboarding.Features.SendMail;

internal sealed class SendMailValidator : AbstractValidator<SendMailCommand>
{
    public SendMailValidator()
    {
        RuleFor(x => x.To).NotEmpty().WithMessage("Enter at least one recipient.")
            .Must(to => to.Count <= 20).WithMessage("Enter at most 20 recipients.");
        RuleForEach(x => x.To).NotEmpty().WithMessage("Enter the address.").EmailAddress().WithMessage("The email format is not valid.");
        RuleFor(x => x.Subject).NotEmpty().WithMessage("Enter the subject.")
            .MaximumLength(OnboardingMail.MaxSubjectLength).WithMessage("The subject can have at most 200 characters.")
            .Must(s => !s.Contains('\n') && !s.Contains('\r')).WithMessage("The subject must be one line.");
        RuleFor(x => x.Body).NotEmpty().WithMessage("Enter the text.")
            .MaximumLength(OnboardingMail.MaxBodyLength).WithMessage("The text can have at most 20000 characters.");
        RuleFor(x => x.TemplateId).Must(id => MailTemplates.Exists(id!.Value)).WithMessage("Select a mail template from the list.")
            .When(x => x.TemplateId is not null);
    }
}
