namespace HRM.Offboarding.Features.PostOffboardingMessage;

/// <summary>Posts a message. Operation <c>postOffboardingMessage</c>.</summary>
internal sealed record PostOffboardingMessageCommand(long CaseId, MessageWriteBody Body) : ICommand<CaseMessageResponse>;
