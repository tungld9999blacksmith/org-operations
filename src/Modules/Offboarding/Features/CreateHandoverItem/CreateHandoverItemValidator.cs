namespace HRM.Offboarding.Features.CreateHandoverItem;

internal sealed class CreateHandoverItemValidator : AbstractValidator<CreateHandoverItemCommand>
{
    public CreateHandoverItemValidator() => RuleFor(x => x.Body).SetValidator(new HandoverItemBodyValidator()).OverridePropertyName(string.Empty);
}
