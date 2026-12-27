using HRM.Onboarding.Common.Files;

namespace HRM.Onboarding.Features.UploadLibraryItem;

/// <summary>Adds a file to the library of a process. Operation <c>uploadLibraryItem</c>.</summary>
internal sealed record UploadLibraryItemCommand(long ProcessId, UploadedFile File, string? Note) : ICommand<LibraryItemResponse>;
