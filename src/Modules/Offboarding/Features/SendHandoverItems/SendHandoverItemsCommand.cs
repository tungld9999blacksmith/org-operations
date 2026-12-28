namespace HRM.Offboarding.Features.SendHandoverItems;

/// <summary>Sends draft items to their receivers. Operation <c>sendHandoverItems</c>.</summary>
internal sealed record SendHandoverItemsCommand(long LeaverId, HandoverSendBody Body) : ICommand<HandoverListResponse>;
