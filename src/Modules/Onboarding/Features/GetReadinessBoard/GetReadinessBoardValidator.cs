namespace HRM.Onboarding.Features.GetReadinessBoard;

internal sealed class GetReadinessBoardValidator : AbstractValidator<GetReadinessBoardQuery>
{
    public GetReadinessBoardValidator() =>
        RuleFor(x => x.TimeStatus).Must(s => s is null || ApiNames.TryParse<TimeStatus>(s, out _)).WithMessage("The time status is not valid.");
}
