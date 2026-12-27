using HRM.Notifications.Interfaces;

namespace HRM.Onboarding.Features.PostTrackMessage;

internal sealed class PostTrackMessageHandler(
    CaseAccess access, CaseItems caseItems, ICaseRecordRepository records, NameBookFactory names, INotifier notifier, IAuditLog audit,
    IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<PostTrackMessageCommand, Result<TrackMessageResponse>>
{
    public async Task<Result<TrackMessageResponse>> Handle(PostTrackMessageCommand request, CancellationToken cancellationToken)
    {
        var context = await access.LoadAsync(request.CaseId, cancellationToken);
        if (context.IsFailure)
        {
            return OnboardingErrors.Forward<TrackMessageResponse>(context);
        }

        var (process, onboardingCase, _, isNewHire) = context.Value;
        if (!context.Value.VisibleChannels.Contains(request.Channel))
        {
            return Fail.Denied<TrackMessageResponse>("You cannot write in this channel.");
        }

        var itemCode = string.IsNullOrWhiteSpace(request.ItemCode) ? null : request.ItemCode.Trim();
        if (itemCode is not null && (await caseItems.ForAsync(process, onboardingCase, cancellationToken)).All(i => i.Code != itemCode))
        {
            return Fail.Invalid<TrackMessageResponse>("Select an item of this case.", "itemCode");
        }

        var name = (await names.ForAsync([process], [user.UserId], cancellationToken)).Person(user.UserId) ?? $"User {user.UserId}";
        var message = new TrackMessage(onboardingCase.Id, request.Channel, request.Text.Trim(), itemCode, user.UserId, name,
            isNewHire ? OnboardingRoles.NewHire : OnboardingRoles.Main(user), clock.UtcNow);
        records.Add(message);
        audit.Add("MESSAGE_POSTED", "case", onboardingCase.Id, ApiNames.ToApiName(request.Channel));

        // The text is not repeated in the notification: a list of notifications is shown on more screens than the case.
        var link = $"/onboarding/cases/{onboardingCase.Id}";
        if (isNewHire)
        {
            notifier.ToRole(OnboardingRoles.OnbHr, "CASE_MESSAGE", $"New message from {name}", link);
        }
        else if (request.Channel == MessageChannel.Common && onboardingCase is { IsActive: true, PortalUserId: { } portalUserId })
        {
            notifier.ToUser(portalUserId, "CASE_MESSAGE", $"New message from {name}", "/portal");
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<TrackMessageResponse>.Success(TrackMessageResponse.From(message));
    }
}
