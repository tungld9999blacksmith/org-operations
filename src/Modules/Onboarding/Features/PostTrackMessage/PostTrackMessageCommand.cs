using System.Text.Json.Serialization;

namespace HRM.Onboarding.Features.PostTrackMessage;

/// <summary>Writes a message on a case (AC-UC-ONB-18). Operation <c>postTrackMessage</c>.</summary>
internal sealed record PostTrackMessageCommand(long CaseId, MessageChannel Channel, string Text, string? ItemCode) : ICommand<TrackMessageResponse>;

internal sealed record TrackMessageBody(
    [property: JsonRequired] MessageChannel Channel, [property: JsonRequired] string Text, string? ItemCode);
