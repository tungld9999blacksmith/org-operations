using System.Text.Json.Serialization;

namespace HRM.Onboarding.Features.VerifyOriginalDocument;

/// <summary>
/// HR Admin compared the hard copy and handed it back (BR-DOC-05, 06). Differences send the document back for a supplement.
/// Operation <c>verifyOriginalDocument</c>.
/// </summary>
internal sealed record VerifyOriginalDocumentCommand(long DocumentId, bool OriginalReturned, string? Differences) : ICommand<DocumentResponse>;

internal sealed record OriginalVerifyBody([property: JsonRequired] bool OriginalReturned, string? Differences);
