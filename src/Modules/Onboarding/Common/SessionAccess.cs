using HRM.Organization.Interfaces;

namespace HRM.Onboarding.Common;

/// <summary>Orientation sessions are run by HR Onboarding or by support staff of Learning and Development (AC-UC-ONB-08).</summary>
internal sealed class SessionAccess(IOrganizationDirectory directory, IProcessRepository processes, ICurrentUser user)
{
    public async Task<bool> CanRunAsync(CancellationToken cancellationToken) =>
        OnboardingAccess.CanManage(user)
        || (user.IsInRole(OnboardingRoles.SupportStaff)
            && (await directory.FindEmployeeAsync(user.UserId, cancellationToken))?.DepartmentCode == DepartmentCodes.LearningAndDevelopment);

    public async Task<IReadOnlyList<SessionResponse>> ToResponsesAsync(
        IReadOnlyCollection<OnboardingSession> sessions, CancellationToken cancellationToken)
    {
        var caseIds = sessions.SelectMany(s => s.Attendees).Select(a => a.CaseId).Distinct().ToList();
        var names = (await processes.ListByCasesAsync(caseIds, cancellationToken))
            .SelectMany(p => p.Cases.Select(c => (c.Id, p.PersonOf(c).FullName))).ToDictionary(x => x.Id, x => x.FullName);
        return sessions.Select(s => new SessionResponse(s.Id, s.Title, s.StartAt, s.EndAt, s.Room,
            s.Attendees.OrderBy(a => a.Id).Select(a => new SessionAttendeeResponse(
                a.CaseId, names.GetValueOrDefault(a.CaseId), a.Present, a.Score, a.Attempts, a.PassedAt is not null)).ToList())).ToList();
    }
}

internal sealed record SessionListResponse(IReadOnlyList<SessionResponse> Items);

internal sealed record SessionResponse(
    long Id, string Title, DateTimeOffset StartAt, DateTimeOffset EndAt, string? Room, IReadOnlyList<SessionAttendeeResponse> Attendees);

internal sealed record SessionAttendeeResponse(long CaseId, string? Name, bool? Present, decimal? Score, int Attempts, bool Passed);
