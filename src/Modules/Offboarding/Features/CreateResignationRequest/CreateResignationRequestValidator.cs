namespace HRM.Offboarding.Features.CreateResignationRequest;

internal sealed class CreateResignationRequestValidator : AbstractValidator<CreateResignationRequestCommand>
{
    public CreateResignationRequestValidator()
    {
        RuleFor(x => x.Body.ReasonCode).IsInEnum().WithMessage("Select the reason.").OverridePropertyName("reasonCode");
        RuleFor(x => x.Body.Note).MaximumLength(ResignationRequest.MaxNoteLength).WithMessage("The note can have at most 2000 characters.")
            .OverridePropertyName("note");
    }
}
