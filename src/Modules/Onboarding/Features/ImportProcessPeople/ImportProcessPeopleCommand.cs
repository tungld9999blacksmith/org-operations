using HRM.Onboarding.Common.Files;

namespace HRM.Onboarding.Features.ImportProcessPeople;

/// <summary>
/// Adds new hires from an Excel or CSV list, or from a scanned list read by OCR (AC-UC-ONB-17). Operation <c>importProcessPeople</c>.
/// The file is not stored: it can contain identity numbers.
/// </summary>
internal sealed record ImportProcessPeopleCommand(long ProcessId, UploadedFile File) : ICommand<PeopleImportResponse>;
