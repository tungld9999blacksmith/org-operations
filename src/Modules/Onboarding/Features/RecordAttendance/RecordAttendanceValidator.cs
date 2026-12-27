namespace HRM.Onboarding.Features.RecordAttendance;

internal sealed class RecordAttendanceValidator : AbstractValidator<RecordAttendanceCommand>
{
    public RecordAttendanceValidator() =>
        RuleFor(x => x.Records).NotEmpty().WithMessage("Record at least one new hire.")
            .Must(r => r.Select(x => x.CaseId).Distinct().Count() == r.Count).WithMessage("Each new hire can appear only once.");
}
