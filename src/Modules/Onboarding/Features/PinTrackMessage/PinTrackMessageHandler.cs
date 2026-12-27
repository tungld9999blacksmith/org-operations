namespace HRM.Onboarding.Features.PinTrackMessage;

internal sealed class PinTrackMessageHandler(
    ICaseRecordRepository records, IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<PinTrackMessageCommand, Result<TrackMessageResponse>>
{
    public async Task<Result<TrackMessageResponse>> Handle(PinTrackMessageCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(user))
        {
            return Fail.Denied<TrackMessageResponse>("Only HR Onboarding can pin messages.");
        }

        if (await records.FindMessageAsync(request.CaseId, request.MessageId, cancellationToken) is not { } message)
        {
            return Fail.NotFound<TrackMessageResponse>("Message", request.MessageId);
        }

        message.TogglePin(clock.UtcNow);
        audit.Add(message.PinnedAt is null ? "MESSAGE_UNPINNED" : "MESSAGE_PINNED", "case", request.CaseId, $"message:{message.Id}");
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<TrackMessageResponse>.Success(TrackMessageResponse.From(message));
    }
}
