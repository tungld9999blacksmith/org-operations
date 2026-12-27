using System.Globalization;
using HRM.Notifications.Interfaces;

namespace HRM.Onboarding.Features.CreateSession;

internal sealed class CreateSessionHandler(
    SessionAccess access, IProcessRepository processes, ICaseRecordRepository records, INotifier notifier, IAuditLog audit, IUnitOfWork unitOfWork,
    ICurrentUser user, IClock clock, WorkSchedule schedule)
    : IRequestHandler<CreateSessionCommand, Result<SessionResponse>>
{
    public async Task<Result<SessionResponse>> Handle(CreateSessionCommand request, CancellationToken cancellationToken)
    {
        if (!await access.CanRunAsync(cancellationToken))
        {
            return Fail.Denied<SessionResponse>("Only HR Onboarding and Learning and Development can plan sessions.");
        }

        if (request.StartAt <= clock.UtcNow)
        {
            return Fail.Invalid<SessionResponse>("Select a start time in the future.", "startAt");
        }

        var cases = (await processes.ListByCasesAsync(request.CaseIds, cancellationToken))
            .Where(p => p.Status == ProcessStatus.Running).SelectMany(p => p.Cases).Where(c => c.IsActive).ToDictionary(c => c.Id);
        var unknown = request.CaseIds.Select((id, i) => (id, i)).Where(x => !cases.ContainsKey(x.id))
            .Select(x => new Error(ErrorCodes.ValidationFailed, "The new hire has no open case in a running process.", $"caseIds[{x.i}]")).ToArray();
        if (unknown.Length > 0)
        {
            return Result<SessionResponse>.Failure(ErrorCodes.ValidationFailed, unknown);
        }

        var startAt = request.StartAt.ToUniversalTime();
        var endAt = request.EndAt.ToUniversalTime();
        if (!string.IsNullOrWhiteSpace(request.Room) && await records.RoomTakenAsync(request.Room.Trim(), startAt, endAt, cancellationToken))
        {
            return Fail.Conflict<SessionResponse>("The room is taken at that time. Select another room or time.", "room");
        }

        var session = new OnboardingSession(request.Title, startAt, endAt, request.Room, request.CaseIds, user.UserId, clock.UtcNow);
        records.Add(session);
        var when = TimeZoneInfo.ConvertTime(startAt, schedule.Zone).ToString("dd/MM/yyyy HH:mm", CultureInfo.InvariantCulture);
        foreach (var portalUserId in request.CaseIds.Distinct().Select(id => cases[id].PortalUserId).OfType<long>())
        {
            notifier.ToUser(portalUserId, "SESSION_PLANNED", $"{session.Title} at {when}", "/portal");
        }

        audit.Add("SESSION_CREATED", "session", null, session.Title);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<SessionResponse>.Success((await access.ToResponsesAsync([session], cancellationToken))[0]);
    }
}
