namespace HRM.Onboarding.Features.ListLibraryItems;

/// <summary>
/// Documents of a process. Operations <c>listLibraryItems</c> (all) and <c>listExportedDocuments</c> (only what HR sent or applied).
/// </summary>
internal sealed record ListLibraryItemsQuery(long ProcessId, bool ExportsOnly) : IQuery<LibraryListResponse>;
