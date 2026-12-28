namespace HRM.Offboarding.Features.CreateResignationRequest;

/// <summary>Submits a resignation request, by the employee or by HR on behalf. Operation <c>createResignationRequest</c>.</summary>
internal sealed record CreateResignationRequestCommand(ResignationCreateBody Body) : ICommand<ResignationResponse>;
