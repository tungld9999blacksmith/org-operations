namespace HRM.Offboarding.Features.RespondHandoverItem;

/// <summary>The receiver confirms, questions or returns an item. Operation <c>respondHandoverItem</c>.</summary>
internal sealed record RespondHandoverItemCommand(long ItemId, HandoverResponseBody Body) : ICommand<HandoverItemResponse>;
