namespace HRM.Offboarding.Features.SubmitClearance;

internal sealed class SubmitClearanceValidator : AbstractValidator<SubmitClearanceCommand>
{
    public SubmitClearanceValidator()
    {
        RuleFor(x => x.Body.Result).Must(r => r is ClearanceStatus.NoneOutstanding or ClearanceStatus.Outstanding)
            .WithMessage("Select that nothing is outstanding, or that something is.").OverridePropertyName("result");
        RuleFor(x => x.Body.Basis).MaximumLength(Clearance.MaxBasisLength).WithMessage("The basis can have at most 1000 characters.")
            .OverridePropertyName("basis");
        RuleFor(x => x.Body.Amount).LessThanOrEqualTo(100_000_000_000).WithMessage("Check the amount: it is too large.").OverridePropertyName("amount");
    }
}
