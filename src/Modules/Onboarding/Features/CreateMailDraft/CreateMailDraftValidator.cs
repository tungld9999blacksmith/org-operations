namespace HRM.Onboarding.Features.CreateMailDraft;

internal sealed class CreateMailDraftValidator : AbstractValidator<CreateMailDraftCommand>
{
    public CreateMailDraftValidator() =>
        RuleFor(x => x.TemplateId).Must(MailTemplates.Exists).WithMessage("Select a mail template from the list.");
}
