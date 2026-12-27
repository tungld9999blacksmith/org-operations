using HRM.Onboarding.Interfaces;
using HRM.Platform.Abstractions.Ocr;
using Microsoft.Extensions.Options;

namespace HRM.Onboarding.Common.Documents;

internal enum OcrOutcome
{
    Done,

    /// <summary>No engine: the fields are typed by hand (NFR-AI-05).</summary>
    Unavailable,

    /// <summary>Too slow or a temporary error: try again in the background.</summary>
    Later,
}

/// <summary>
/// Reads a document and checks the result. Depends only on <see cref="IDocumentOcr"/>: no OCR model is integrated yet, see
/// technical-notebook/backend/guide/ocr-integration.md.
/// </summary>
internal sealed class DocumentReader(IDocumentOcr ocr, IOptions<OnboardingOptions> options)
{
    public static bool NeedsOcr(DocumentType type) => type is { OcrAllowed: true, Fields.Count: > 0 };

    public async Task<OcrOutcome> ReadAsync(
        OnboardingDocument document, Stream content, string personName, TimeSpan timeout, CancellationToken cancellationToken)
    {
        var type = DocumentCatalog.Find(document.DocType)!;
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        limit.CancelAfter(timeout);
        try
        {
            var result = await ocr.ExtractFieldsAsync(new OcrRequest(content, document.ContentType!, type.Code, type.Fields.Select(f => f.Key).ToList(),
                new Dictionary<string, string> { [DocumentCatalog.FullName] = personName }), limit.Token).WaitAsync(limit.Token);
            document.ApplyOcr(result.Fields.Select(f => (f.Key, f.Value, f.Confidence)), options.Value.OcrThreshold);
            return OcrOutcome.Done;
        }
        catch (OcrUnavailableException)
        {
            document.SkipOcr();
            return OcrOutcome.Unavailable;
        }
        catch (Exception) when (!cancellationToken.IsCancellationRequested)
        {
            return OcrOutcome.Later;
        }
    }

    public void Check(OnboardingDocument document, IEnumerable<OnboardingDocument> all, string personName, DateOnly startDate) =>
        document.SetFlags(DocumentChecker.Check(document, all, personName, startDate, options.Value.OcrThreshold));
}
