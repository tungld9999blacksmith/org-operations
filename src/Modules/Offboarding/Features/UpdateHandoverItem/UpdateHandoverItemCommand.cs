namespace HRM.Offboarding.Features.UpdateHandoverItem;

/// <summary>Changes an item that is a draft or that the receiver questioned or returned. Operation <c>updateHandoverItem</c>.</summary>
internal sealed record UpdateHandoverItemCommand(long ItemId, HandoverItemBody Body) : ICommand<HandoverItemResponse>;
