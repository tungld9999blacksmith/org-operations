namespace HRM.Onboarding.Features.AcknowledgePolicy;

/// <summary>The new hire confirms having read a policy (NV-06). Operation <c>acknowledgePolicy</c>.</summary>
internal sealed record AcknowledgePolicyCommand(long PolicyId) : ICommand<PortalHomeResponse>;
