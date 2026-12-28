namespace HRM.Offboarding.Features.ConfirmHandoverComplete;

/// <summary>The line manager confirms that the handover is complete. Operation <c>confirmHandoverComplete</c>.</summary>
internal sealed record ConfirmHandoverCompleteCommand(long LeaverId) : ICommand<HandoverListResponse>;
