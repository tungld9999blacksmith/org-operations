using HRM.Notifications.Interfaces;
using HRM.Onboarding.Interfaces;
using HRM.Organization.Interfaces;
using Microsoft.Extensions.Options;

namespace HRM.Onboarding.Features.UpdateIntegrationPlan;

internal sealed class UpdateIntegrationPlanHandler(
    CaseAccess access, ICaseRecordRepository records, IOrganizationDirectory directory, IOptions<OnboardingOptions> options, INotifier notifier,
    IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<UpdateIntegrationPlanCommand, Result<IntegrationPlanBody>>
{
    public async Task<Result<IntegrationPlanBody>> Handle(UpdateIntegrationPlanCommand request, CancellationToken cancellationToken)
    {
        if (!user.IsInRole(OnboardingRoles.LineManager))
        {
            return Fail.Denied<IntegrationPlanBody>("Only the line manager can write the integration plan.");
        }

        var context = await access.LoadAsync(request.CaseId, cancellationToken);
        if (context.IsFailure)
        {
            return OnboardingErrors.Forward<IntegrationPlanBody>(context);
        }

        var (process, onboardingCase, person, _) = context.Value;
        if (person.ManagerId != user.UserId)
        {
            return Fail.NotFound<IntegrationPlanBody>("Case", request.CaseId);
        }

        if (!onboardingCase.IsActive)
        {
            return Fail.Conflict<IntegrationPlanBody>("The case is closed or being cancelled.", $"case:{onboardingCase.Id}");
        }

        var (buddyId, goals, checkins) = (request.Plan.BuddyUserId, request.Plan.Goals ?? [], request.Plan.Checkins ?? []);
        if (buddyId is { } id && (id == user.UserId || await directory.FindEmployeeAsync(id, cancellationToken) is null))
        {
            return Fail.Invalid<IntegrationPlanBody>("Select a colleague of the new hire as buddy.", "buddyUserId");
        }

        var probationEnd = process.StartDate.AddDays(options.Value.ProbationDays);
        var outside = checkins.Select((c, i) => (c, i)).Where(x => x.c.At < process.StartDate || x.c.At > probationEnd)
            .Select(x => new Error(ErrorCodes.ValidationFailed,
                $"Select a date from {process.StartDate:dd'/'MM'/'yyyy} to {probationEnd:dd'/'MM'/'yyyy} (probation).", $"checkins[{x.i}].at")).ToArray();
        if (outside.Length > 0)
        {
            return Result<IntegrationPlanBody>.Failure(ErrorCodes.ValidationFailed, outside);
        }

        var plan = (await records.ListPlansAsync([onboardingCase.Id], cancellationToken)).FirstOrDefault();
        if (plan is null)
        {
            plan = new IntegrationPlan(onboardingCase.Id);
            records.Add(plan);
        }

        if (buddyId is { } newBuddy && newBuddy != plan.BuddyUserId)
        {
            notifier.ToUser(newBuddy, "BUDDY_CHOSEN", $"You are the buddy of {person.FullName}", $"/onboarding/cases/{onboardingCase.Id}");
        }

        plan.Update(buddyId, goals.Select(g => new PlanGoal { Milestone = g.Milestone, Text = g.Text.Trim() }),
            checkins.Select(c => new PlanCheckin { At = c.At, Note = string.IsNullOrWhiteSpace(c.Note) ? null : c.Note.Trim() }), user.UserId, clock.UtcNow);
        audit.Add("INTEGRATION_PLAN_UPDATED", "case", onboardingCase.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<IntegrationPlanBody>.Success(IntegrationPlanBody.From(plan));
    }
}
