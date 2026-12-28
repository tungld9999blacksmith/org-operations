namespace HRM.Offboarding.Features.WithdrawResignationRequest;

/// <summary>Withdraws a request before the last working day when the company agrees (BR-OFB-04). Operation <c>withdrawResignationRequest</c>.</summary>
internal sealed record WithdrawResignationRequestCommand(long ResignationId, WithdrawBody Body) : ICommand<ResignationResponse>;
