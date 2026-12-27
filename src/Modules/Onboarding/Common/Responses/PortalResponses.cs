namespace HRM.Onboarding.Common.Responses;

internal sealed record PortalHomeResponse(
    PortalNextStepResponse NextStep,
    IReadOnlyList<PortalTodoResponse> Todos,
    IReadOnlyList<DocumentResponse> Documents,
    IReadOnlyList<StepResponse> Schedule,
    long CaseId,
    PortalConsentResponse Consent,
    IReadOnlyList<PortalPolicyResponse> Policies);

internal sealed record PortalNextStepResponse(DateTimeOffset? At, string? Place, string? Meet, string? Bring, string? Action);

/// <param name="Id">ID of the outcome, prep task or session behind the item; null for the fixed items.</param>
internal sealed record PortalTodoResponse(
    long? Id, string Code, string Title, bool Done, DateTimeOffset DueAt, TimeStatus TimeStatus, DateTimeOffset? CompletedAt);

/// <param name="PolicyVersion">Version to send to <c>recordConsent</c>.</param>
internal sealed record PortalConsentResponse(string PolicyVersion, bool Agreed);

internal sealed record PortalPolicyResponse(long Id, string Title, string? Url, DateTimeOffset? AcknowledgedAt);
