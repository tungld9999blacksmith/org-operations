namespace HRM.Offboarding.Features.AddLeavers;

/// <summary>Adds leavers to a draft case. Operation <c>addLeavers</c>.</summary>
internal sealed record AddLeaversCommand(long CaseId, LeaversAddBody Body) : ICommand<CaseDetailResponse>;
