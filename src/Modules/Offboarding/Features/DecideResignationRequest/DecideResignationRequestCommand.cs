namespace HRM.Offboarding.Features.DecideResignationRequest;

/// <summary>Approves or rejects at the current step. Nobody decides their own request (BR-OFB-03). Operation <c>decideResignationRequest</c>.</summary>
internal sealed record DecideResignationRequestCommand(long ResignationId, ResignationDecisionBody Body) : ICommand<ResignationResponse>;
