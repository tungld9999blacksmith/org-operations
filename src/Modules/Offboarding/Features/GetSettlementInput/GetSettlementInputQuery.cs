namespace HRM.Offboarding.Features.GetSettlementInput;

/// <summary>Settlement figures with their sources; the leaver sees them after they are locked (BR-OFB-09). Operation <c>getSettlementInput</c>.</summary>
internal sealed record GetSettlementInputQuery(long LeaverId) : IQuery<SettlementInputResponse>;
