namespace HRM.Offboarding.Features.WithdrawResignationRequest;

internal sealed class WithdrawResignationRequestValidator : AbstractValidator<WithdrawResignationRequestCommand>
{
    public WithdrawResignationRequestValidator()
    {
        RuleFor(x => x.Body.Reason).NotEmpty().WithMessage("Enter the reason.")
            .MaximumLength(ResignationRequest.MaxNoteLength).WithMessage("The reason can have at most 2000 characters.").OverridePropertyName("reason");
        RuleFor(x => x.Body.CompanyAgreed).Equal(true).WithMessage("Confirm that the company agrees to the withdrawal.")
            .OverridePropertyName("companyAgreed");
    }
}
