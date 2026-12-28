namespace HRM.Offboarding.Features.ListOffboardingLibrary;

/// <summary>Imported documents of a case. Operation <c>listOffboardingLibrary</c>.</summary>
internal sealed record ListOffboardingLibraryQuery(long CaseId) : IQuery<OffboardingLibraryResponse>;
