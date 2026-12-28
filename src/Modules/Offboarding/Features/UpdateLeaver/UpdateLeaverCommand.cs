namespace HRM.Offboarding.Features.UpdateLeaver;

/// <summary>Changes the contract type, the manager or the agreement of a leaver. Operation <c>updateLeaver</c>.</summary>
internal sealed record UpdateLeaverCommand(long CaseId, long LeaverId, LeaverUpdateBody Body) : ICommand<LeaverResponse>;
