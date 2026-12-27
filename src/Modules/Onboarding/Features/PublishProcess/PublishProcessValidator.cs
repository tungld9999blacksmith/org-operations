using FluentValidation;

namespace HRM.Onboarding.Features.PublishProcess;

internal sealed class PublishProcessValidator : AbstractValidator<PublishProcessCommand>
{
    public PublishProcessValidator()
    {
        RuleFor(x => x.ProcessId).GreaterThan(0).WithMessage("The process ID is not valid.");
    }
}
