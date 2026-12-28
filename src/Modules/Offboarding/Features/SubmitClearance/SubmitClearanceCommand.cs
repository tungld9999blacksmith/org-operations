namespace HRM.Offboarding.Features.SubmitClearance;

/// <summary>A department confirms that nothing is outstanding, or records an amount with its basis (BR-OFB-08). Operation <c>submitClearance</c>.</summary>
internal sealed record SubmitClearanceCommand(long ClearanceId, ClearanceSubmitBody Body) : ICommand<ClearanceResponse>;
