namespace HRM.Offboarding.Features.GetMyHandoverInbox;

/// <summary>Inbox of a handover receiver. Operation <c>getMyHandoverInbox</c>.</summary>
internal sealed record GetMyHandoverInboxQuery() : IQuery<ReceiverHomeResponse>;
