namespace HRM.Offboarding.Features.DecideResignationRequest;

internal sealed class DecideResignationRequestValidator : AbstractValidator<DecideResignationRequestCommand>
{
    public DecideResignationRequestValidator()
    {
        RuleFor(x => x.Body.Decision).IsInEnum().WithMessage("Select approve or reject.").OverridePropertyName("decision");
        RuleFor(x => x.Body.Note).NotEmpty().When(x => x.Body.Decision == ApprovalDecision.Reject)
            .WithMessage("Enter the reason for the rejection.").OverridePropertyName("note");
        RuleFor(x => x.Body.Note).MaximumLength(ResignationRequest.MaxNoteLength).WithMessage("The note can have at most 2000 characters.")
            .OverridePropertyName("note");
    }
}
