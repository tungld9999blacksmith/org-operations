using HRM.Notifications.Interfaces;
using HRM.Onboarding.Interfaces;
using Microsoft.Extensions.Options;

namespace HRM.Onboarding.Features.RecordAttendance;

internal sealed class RecordAttendanceHandler(
    SessionAccess access, ICaseRecordRepository records, IProcessRepository processes, IOptions<OnboardingOptions> options, INotifier notifier,
    IAuditLog audit, IUnitOfWork unitOfWork, IClock clock)
    : IRequestHandler<RecordAttendanceCommand, Result<SessionResponse>>
{
    public async Task<Result<SessionResponse>> Handle(RecordAttendanceCommand request, CancellationToken cancellationToken)
    {
        if (!await access.CanRunAsync(cancellationToken))
        {
            return Fail.Denied<SessionResponse>("Only HR Onboarding and Learning and Development can record attendance.");
        }

        if (await records.FindSessionAsync(request.SessionId, cancellationToken) is not { } session)
        {
            return Fail.NotFound<SessionResponse>("Session", request.SessionId);
        }

        var recorded = session.Record(request.Records.Select(r => (r.CaseId, r.Present, r.Score)).ToList(),
            options.Value.PassScore, options.Value.MaxTestAttempts, clock.UtcNow);
        if (recorded.IsFailure)
        {
            return OnboardingErrors.Forward<SessionResponse>(recorded);
        }

        foreach (var process in await processes.ListByCasesAsync(recorded.Value, cancellationToken))
        {
            foreach (var onboardingCase in process.Cases.Where(c => recorded.Value.Contains(c.Id)))
            {
                var person = process.PersonOf(onboardingCase);
                var title = $"{person.FullName} has not passed \"{session.Title}\" and has no attempt left";
                var link = $"/onboarding/cases/{onboardingCase.Id}";
                notifier.ToRole(OnboardingRoles.OnbHr, "TEST_FAILED", title, link);
                if (person.ManagerId is { } managerId)
                {
                    notifier.ToUser(managerId, "TEST_FAILED", title, link);
                }
            }
        }

        audit.Add("ATTENDANCE_RECORDED", "session", session.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<SessionResponse>.Success((await access.ToResponsesAsync([session], cancellationToken))[0]);
    }
}
