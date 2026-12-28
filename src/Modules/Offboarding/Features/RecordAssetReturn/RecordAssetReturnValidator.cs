namespace HRM.Offboarding.Features.RecordAssetReturn;

internal sealed class RecordAssetReturnValidator : AbstractValidator<RecordAssetReturnCommand>
{
    public RecordAssetReturnValidator()
    {
        RuleFor(x => x.Body.Condition).IsInEnum().WithMessage("Select the condition.").OverridePropertyName("condition");
        RuleFor(x => x.Body.Note).NotEmpty().When(x => x.Body.Condition != ReturnCondition.Good)
            .WithMessage("Describe the damage or how the asset went missing.").OverridePropertyName("note");
        RuleFor(x => x.Body.Note).MaximumLength(ReturnItem.MaxNoteLength).WithMessage("The note can have at most 1000 characters.")
            .OverridePropertyName("note");
        RuleFor(x => x.Body.EvidenceFileIds).Must(f => f is null || f.Count <= 10).WithMessage("Add at most 10 files.")
            .OverridePropertyName("evidenceFileIds");
    }
}
