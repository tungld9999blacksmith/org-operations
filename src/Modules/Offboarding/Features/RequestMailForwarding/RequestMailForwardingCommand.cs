namespace HRM.Offboarding.Features.RequestMailForwarding;

/// <summary>The line manager requests mail forwarding with an end date (BR-OFB-07). Operation <c>requestMailForwarding</c>.</summary>
internal sealed record RequestMailForwardingCommand(long RevocationId, ForwardingBody Body) : ICommand<AccessRevocationResponse>;
