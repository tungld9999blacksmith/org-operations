namespace HRM.Onboarding.Features.PinTrackMessage;

/// <summary>Pins a message, or unpins it when it is pinned. Operation <c>pinTrackMessage</c>.</summary>
internal sealed record PinTrackMessageCommand(long CaseId, long MessageId) : ICommand<TrackMessageResponse>;
