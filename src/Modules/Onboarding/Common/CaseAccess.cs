using HRM.Organization.Interfaces;

namespace HRM.Onboarding.Common;

internal sealed record CaseContext(OnboardingProcess Process, OnboardingCase Case, ProcessPerson Person, bool IsNewHire)
{
    /// <summary>The new hire never sees the internal channel (AC-UC-ONB-18).</summary>
    public IReadOnlyCollection<MessageChannel> VisibleChannels =>
        IsNewHire ? [MessageChannel.Common] : [MessageChannel.Common, MessageChannel.Internal];
}

/// <summary>
/// Loads a case the caller may see: HR sees all, a manager their team, a buddy their mentee, support the cases with work for them,
/// a new hire their own open case. Anything else is reported as "not found", so its existence is not revealed.
/// </summary>
internal sealed class CaseAccess(IProcessRepository processes, ICaseRecordRepository records, IOrganizationDirectory directory, ICurrentUser user)
{
    public async Task<Result<CaseContext>> LoadAsync(long caseId, CancellationToken cancellationToken)
    {
        if (OnboardingRoles.Main(user) is null)
        {
            return Fail.Denied<CaseContext>("Your role cannot view onboarding cases.");
        }

        var process = await processes.FindByCaseAsync(caseId, cancellationToken);
        if (process?.FindCase(caseId) is not { } onboardingCase)
        {
            return Fail.NotFound<CaseContext>("Case", caseId);
        }

        var person = process.PersonOf(onboardingCase);
        if (await IsStaffOnCaseAsync(process, onboardingCase, person, cancellationToken))
        {
            return Result<CaseContext>.Success(new CaseContext(process, onboardingCase, person, IsNewHire: false));
        }

        return user.IsInRole(OnboardingRoles.NewHire) && onboardingCase.IsActive && onboardingCase.PortalUserId == user.UserId
            ? Result<CaseContext>.Success(new CaseContext(process, onboardingCase, person, IsNewHire: true))
            : Fail.NotFound<CaseContext>("Case", caseId);
    }

    /// <summary>The open case of the signed-in new hire.</summary>
    public async Task<Result<CaseContext>> LoadOwnAsync(CancellationToken cancellationToken)
    {
        if (!user.IsInRole(OnboardingRoles.NewHire))
        {
            return Fail.Denied<CaseContext>("Only a new hire can use the portal.");
        }

        var process = await processes.FindByPortalUserAsync(user.UserId, cancellationToken);
        return process?.Cases.FirstOrDefault(c => c.PortalUserId == user.UserId) is { IsActive: true } onboardingCase
            ? Result<CaseContext>.Success(new CaseContext(process, onboardingCase, process.PersonOf(onboardingCase), IsNewHire: true))
            : Fail.Denied<CaseContext>("You have no open onboarding case.");
    }

    public async Task<long?> MyDepartmentAsync(CancellationToken cancellationToken) =>
        (await directory.FindEmployeeAsync(user.UserId, cancellationToken))?.DepartmentId;

    private async Task<bool> IsStaffOnCaseAsync(
        OnboardingProcess process, OnboardingCase onboardingCase, ProcessPerson person, CancellationToken cancellationToken)
    {
        if (OnboardingAccess.CanView(user) || (user.IsInRole(OnboardingRoles.LineManager) && person.ManagerId == user.UserId))
        {
            return true;
        }

        if (user.IsInRole(OnboardingRoles.Buddy)
            && (await records.ListPlansAsync([onboardingCase.Id], cancellationToken)).Any(p => p.BuddyUserId == user.UserId))
        {
            return true;
        }

        if (!user.IsInRole(OnboardingRoles.SupportStaff) && !user.IsInRole(OnboardingRoles.SupportLead))
        {
            return false;
        }

        var departmentId = await MyDepartmentAsync(cancellationToken);
        return process.ActiveSteps.Any(s =>
            s.OwnerUserId == user.UserId
            || (departmentId is not null && s.OwnerDepartmentId == departmentId)
            || s.Outcomes.Any(o => o.BelongsTo(user.UserId, departmentId)));
    }
}
