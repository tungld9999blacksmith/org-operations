using HRM.Notifications.Interfaces;

namespace HRM.Offboarding.Features.ScheduleHandoverSession;

internal sealed class ScheduleHandoverSessionHandler(
    CaseScope scope, IRecordRepository records, HandoverLists lists, StepTickets calendars, IOrganizationDirectory directory, INotifier notifier,
    IAuditLog audit, ResponseBuilder responses, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock, OffboardingSchedule schedule)
    : IRequestHandler<ScheduleHandoverSessionCommand, Result<HandoverSessionResponse>>
{
    private static readonly string[] Roles = [OffboardingRoles.Leaver, OffboardingRoles.HandoverReceiver, OffboardingRoles.LineManager];

    public async Task<Result<HandoverSessionResponse>> Handle(ScheduleHandoverSessionCommand request, CancellationToken cancellationToken)
    {
        var body = request.Body;
        var loaded = await scope.LoadLeaverAsync(
            request.LeaverId, Roles, (v, l) => HandoverLists.CanWrite(v, l) || v.ReceivesHandover, cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<HandoverSessionResponse>(loaded);
        }

        var (process, leaver, viewer) = loaded.Value;
        if (!HandoverLists.CanWrite(viewer, leaver))
        {
            var items = await records.ListAsync<HandoverItem>([leaver.Id], cancellationToken);
            if (items.All(i => i.ReceiverId != user.UserId || i.Status == HandoverStatus.Draft))
            {
                return Fail.NotFound<HandoverSessionResponse>("Leaver", request.LeaverId);
            }

            if (body.ReceiverId != user.UserId)
            {
                return Fail.Denied<HandoverSessionResponse>("A receiver can plan their own sessions only.");
            }
        }

        if (!process.AcceptsWork)
        {
            return Fail.Conflict<HandoverSessionResponse>("The case is closed.");
        }

        if (await lists.ReceiverProblemAsync(process, leaver, body.ReceiverId, cancellationToken) is { } error)
        {
            return Result<HandoverSessionResponse>.Failure(error.Code, error);
        }

        if (body.StartAt <= clock.UtcNow || schedule.LocalDate(body.StartAt) > process.LastWorkingDay)
        {
            return Fail.Invalid<HandoverSessionResponse>("Select a time from now to the last working day.", "startAt");
        }

        if (body.ConfirmBusy != true)
        {
            foreach (var userId in new[] { body.ReceiverId, leaver.EmployeeId })
            {
                if (await calendars.IsBusyAsync(userId, body.StartAt, body.EndAt, cancellationToken))
                {
                    var name = (await directory.FindEmployeeAsync(userId, cancellationToken))?.FullName ?? $"User {userId}";
                    return Fail.Of<HandoverSessionResponse>(ErrorCodes.AssigneeBusy, $"{name} is busy at that time. Confirm to plan it anyway.", "startAt");
                }
            }
        }

        var session = new HandoverSession(leaver, body.ReceiverId, body.StartAt, body.EndAt, body.Place, body.Topic, user.UserId);
        records.Add(session);
        foreach (var userId in new[] { body.ReceiverId, leaver.EmployeeId }.Where(id => id != user.UserId))
        {
            notifier.ToUser(userId, "HANDOVER_SESSION", $"Handover session with {leaver.FullName} on {TimeParser.Format(schedule.LocalDate(body.StartAt))}",
                userId == leaver.EmployeeId ? Links.LeaverHome : Links.HandoverInbox);
        }

        audit.Add("HANDOVER_SESSION_PLANNED", "offboarding_leaver", leaver.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success((await responses.RecordsAsync([session.ReceiverId], cancellationToken)).ToResponse(session));
    }
}
