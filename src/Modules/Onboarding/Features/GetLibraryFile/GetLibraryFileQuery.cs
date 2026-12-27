using HRM.Onboarding.Common.Files;

namespace HRM.Onboarding.Features.GetLibraryFile;

/// <summary>Content of a library item: the imported file, or the exported text. Operation <c>getLibraryFile</c>.</summary>
internal sealed record GetLibraryFileQuery(long ProcessId, long ItemId) : IQuery<StoredFile>;
