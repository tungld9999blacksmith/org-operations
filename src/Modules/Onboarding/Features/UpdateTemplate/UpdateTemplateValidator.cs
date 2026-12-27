using FluentValidation;
using HRM.Onboarding.Common.Validation;

namespace HRM.Onboarding.Features.UpdateTemplate;

internal sealed class UpdateTemplateValidator : AbstractValidator<UpdateTemplateCommand>
{
    public UpdateTemplateValidator()
    {
        RuleFor(x => x.TemplateId).GreaterThan(0).WithMessage("templateId is not valid.");
        RuleFor(x => x.Draft).SetValidator(new TemplateDraftValidator());
    }
}
