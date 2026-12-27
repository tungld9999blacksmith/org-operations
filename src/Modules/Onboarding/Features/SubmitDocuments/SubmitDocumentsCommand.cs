using System.Text.Json.Serialization;

namespace HRM.Onboarding.Features.SubmitDocuments;

/// <summary>
/// Sends all uploaded documents to HR Admin; missing ones need a date to supply them (BR-DOC-07). Operation <c>submitDocuments</c>.
/// </summary>
internal sealed record SubmitDocumentsCommand(IReadOnlyList<DeferredDocumentBody> Deferred) : ICommand<PortalHomeResponse>;

internal sealed record DocumentsSubmitBody(IReadOnlyList<DeferredDocumentBody>? Deferred);

internal sealed record DeferredDocumentBody([property: JsonRequired] string DocType, [property: JsonRequired] DateOnly DueDate);
