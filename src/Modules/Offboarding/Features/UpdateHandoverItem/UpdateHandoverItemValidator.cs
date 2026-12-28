namespace HRM.Offboarding.Features.UpdateHandoverItem;

internal sealed class UpdateHandoverItemValidator : AbstractValidator<UpdateHandoverItemCommand>
{
    public UpdateHandoverItemValidator() => RuleFor(x => x.Body).SetValidator(new HandoverItemBodyValidator()).OverridePropertyName(string.Empty);
}
