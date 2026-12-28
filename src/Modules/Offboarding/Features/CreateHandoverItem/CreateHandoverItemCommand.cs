namespace HRM.Offboarding.Features.CreateHandoverItem;

/// <summary>Adds a handover item, by the leaver or by the line manager on behalf. Operation <c>createHandoverItem</c>.</summary>
internal sealed record CreateHandoverItemCommand(long LeaverId, HandoverItemBody Body) : ICommand<HandoverItemResponse>;
