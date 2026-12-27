using HRM.Platform.Abstractions.Ocr;

namespace HRM.Platform.Infrastructure.Ocr;

/// <summary>
/// FAKE OCR — REPLACE LATER. It never opens the file: values are invented from the hints and fixed samples, so the review
/// flow can be exercised end to end before an OCR engine is chosen (Q-06, Q-15). Results are deterministic.
/// <para>
/// The confidence is fixed per field: identity fields read well, <c>address</c> and <c>major</c> come back below the usual
/// threshold so the "leave it empty" path (BR-DOC-02) is always visible.
/// </para>
/// </summary>
internal sealed class FakeDocumentOcr : IDocumentOcr
{
    public const string EngineName = "fake-ocr/1";

    private static readonly Dictionary<string, (string Value, decimal Confidence)> Samples = new(StringComparer.Ordinal)
    {
        ["full_name"] = ("NGUYỄN VĂN MẪU", 0.97m),
        ["account_holder"] = ("NGUYEN VAN MAU", 0.95m),
        ["id_number"] = ("001099000001", 0.93m),
        ["date_of_birth"] = ("15/08/1999", 0.96m),
        ["expiry_date"] = ("15/08/2039", 0.92m),
        ["address"] = ("Sample Ward, Hà Nội", 0.61m),
        ["major"] = ("Information Technology", 0.72m),
        ["graduation_year"] = ("2021", 0.94m),
        ["account_number"] = ("0000000001", 0.91m),
        ["bank_name"] = ("Sample Bank", 0.90m),
    };

    public Task<OcrResult> ExtractFieldsAsync(OcrRequest request, CancellationToken cancellationToken = default)
    {
        var fields = request.FieldKeys.Select(key =>
        {
            var known = Samples.TryGetValue(key, out var sample);
            var value = request.Hints.TryGetValue(key, out var hint) ? hint : known ? sample.Value : null;
            return new OcrField(key, value, known ? sample.Confidence : 0m);
        });

        return Task.FromResult(new OcrResult(EngineName, fields.ToList()));
    }

    public Task<IReadOnlyList<OcrPersonRow>> ExtractPeopleAsync(Stream content, string contentType, CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<OcrPersonRow>>(
        [
            new OcrPersonRow(
                new OcrField("fullName", "Nguyễn Văn Mẫu", 0.97m),
                new OcrField("email", "mau.nguyen@example.com", 0.93m),
                new OcrField("jobTitle", "Software Engineer", 0.64m)),
        ]);
}
