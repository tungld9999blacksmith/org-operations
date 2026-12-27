namespace HRM.Platform.Abstractions.Ocr;

/// <summary>
/// Port for reading documents. The business logic (threshold, flags, HR confirmation) lives in the modules and depends only on this
/// interface.
/// <para>
/// REPLACE LATER: no OCR model is integrated yet. The only adapters are <c>FakeDocumentOcr</c> (made-up values, development) and
/// <c>UnavailableDocumentOcr</c> (manual entry). To plug in a real engine, implement this interface in
/// <c>HRM.Platform.Infrastructure/Ocr</c>, add a value to <c>OcrProvider</c> and register it in <c>AddHrmOcr</c>.
/// Steps: technical-notebook/backend/guide/ocr-integration.md.
/// </para>
/// </summary>
public interface IDocumentOcr
{
    /// <summary>Reads the requested fields. A field that cannot be read is returned with a null value or left out.</summary>
    /// <exception cref="OcrUnavailableException">No engine is configured or the engine cannot be reached.</exception>
    Task<OcrResult> ExtractFieldsAsync(OcrRequest request, CancellationToken cancellationToken = default);

    /// <summary>Reads a list of new hires from a scanned document or PDF (<c>importProcessPeople</c>).</summary>
    /// <exception cref="OcrUnavailableException">No engine is configured or the engine cannot be reached.</exception>
    Task<IReadOnlyList<OcrPersonRow>> ExtractPeopleAsync(Stream content, string contentType, CancellationToken cancellationToken = default);
}

/// <param name="FieldKeys">Fields the caller needs, for example <c>full_name</c>.</param>
/// <param name="Hints">Known values by field key. Only the fake adapter uses them; a real engine must ignore them.</param>
public sealed record OcrRequest(
    Stream Content,
    string ContentType,
    string DocumentType,
    IReadOnlyList<string> FieldKeys,
    IReadOnlyDictionary<string, string> Hints);

/// <param name="Engine">Name and version of the engine, kept for traceability.</param>
public sealed record OcrResult(string Engine, IReadOnlyList<OcrField> Fields);

/// <param name="Confidence">0 to 1.</param>
public sealed record OcrField(string Key, string? Value, decimal Confidence);

/// <summary>One person read from a document. Confidence is per field so low values can be left empty (BR-DOC-02).</summary>
public sealed record OcrPersonRow(OcrField FullName, OcrField Email, OcrField JobTitle);

public sealed class OcrUnavailableException(string message, Exception? inner = null) : Exception(message, inner);
