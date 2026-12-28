namespace HRM.Offboarding.Features.ListOffboardingExports;

/// <summary>Exported tickets, emails and documents, with the creator and the AI label. Operation <c>listOffboardingExports</c>.</summary>
internal sealed record ListOffboardingExportsQuery(long CaseId) : IQuery<OffboardingLibraryResponse>;
