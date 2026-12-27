using HRM.Platform.Abstractions.Ocr;

namespace HRM.Platform.Infrastructure.Ocr;

/// <summary>Used when <c>Ocr:Provider = None</c>: every call reports that no engine exists, so users type the values (NFR-AI-05).</summary>
internal sealed class UnavailableDocumentOcr : IDocumentOcr
{
    public Task<OcrResult> ExtractFieldsAsync(OcrRequest request, CancellationToken cancellationToken = default) =>
        throw new OcrUnavailableException("Ocr:Provider is None.");

    public Task<IReadOnlyList<OcrPersonRow>> ExtractPeopleAsync(Stream content, string contentType, CancellationToken cancellationToken = default) =>
        throw new OcrUnavailableException("Ocr:Provider is None.");
}
