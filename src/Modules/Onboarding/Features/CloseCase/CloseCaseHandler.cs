using HRM.Onboarding.Interfaces;
using Microsoft.Extensions.Options;

namespace HRM.Onboarding.Features.CloseCase;

internal sealed class CloseCaseHandler(
    CaseAccess access, CaseItems caseItems, CaseDetails details, IOptions<OnboardingOptions> options, WorkSchedule schedule, IAuditLog audit,
    IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<CloseCaseCommand, Result<CaseDetailResponse>>
{
    public async Task<Result<CaseDetailResponse>> Handle(CloseCaseCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(user))
        {
            return Fail.Denied<CaseDetailResponse>("Only HR Onboarding can close a case.");
        }

        var context = await access.LoadAsync(request.CaseId, cancellationToken);
        if (context.IsFailure)
        {
            return OnboardingErrors.Forward<CaseDetailResponse>(context);
        }

        var (process, onboardingCase, _, _) = context.Value;
        if (!onboardingCase.IsActive)
        {
            return Fail.Conflict<CaseDetailResponse>("The case is already closed or being cancelled.", $"case:{onboardingCase.Id}");
        }

        var now = clock.UtcNow;
        var items = await caseItems.ForAsync(process, onboardingCase, cancellationToken);
        var violations = CaseEvaluator.CloseViolations(items, process.StartDate, schedule.LocalDate(now));
        if (violations.Count > 0)
        {
            return Result<CaseDetailResponse>.Failure(ErrorCodes.CloseConditionsNotMet, violations.ToArray());
        }

        var probationEnd = process.StartDate.AddDays(options.Value.ProbationDays);
        var closed = process.CloseCase(
            onboardingCase.Id, probationEnd, probationEnd.AddDays(-options.Value.ProbationReviewDaysBefore), user.UserId, now);
        if (closed.IsFailure)
        {
            return OnboardingErrors.Forward<CaseDetailResponse>(closed);
        }

        audit.Add("CASE_CLOSED", "case", onboardingCase.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<CaseDetailResponse>.Success(await details.BuildAsync(context.Value, cancellationToken));
    }
}
