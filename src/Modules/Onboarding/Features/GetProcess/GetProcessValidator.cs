using FluentValidation;

namespace HRM.Onboarding.Features.GetProcess;

internal sealed class GetProcessValidator : AbstractValidator<GetProcessQuery>
{
    public GetProcessValidator()
    {
        RuleFor(x => x.ProcessId).GreaterThan(0).WithMessage("The process ID is not valid.");
    }
}
