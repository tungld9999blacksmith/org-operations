using System.Globalization;
using System.Text;

namespace HRM.Onboarding.Domain.Documents;

/// <summary>
/// Rule-based checks C4 to C7 of <c>onboarding/03-ocr-ai-check.md</c>. No AI: the output only points at what HR Admin must look at,
/// and never calls a document forged (BR-DOC-08).
/// </summary>
internal static class DocumentChecker
{
    public const string DateFormat = "dd/MM/yyyy";
    private const int ExpiryWarningDays = 60;
    private const int HealthCheckValidMonths = 6;

    private static readonly string[] DateKeys = [DocumentCatalog.DateOfBirth, DocumentCatalog.ExpiryDate, DocumentCatalog.ExamDate];

    /// <summary>Values that must be equal on every document that has them.</summary>
    private static readonly string[] SharedKeys = [DocumentCatalog.DateOfBirth, DocumentCatalog.IdNumber];

    /// <returns>What to fix, or null when the format is right. An empty value has no format error.</returns>
    public static string? FormatError(string key, string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        var text = value.Trim();
        if (text.Length > OnboardingDocument.MaxValueLength)
        {
            return $"Enter at most {OnboardingDocument.MaxValueLength} characters.";
        }

        if (key == DocumentCatalog.IdNumber && !(text.Length == 12 && text.All(char.IsAsciiDigit)))
        {
            return "Enter the 12-digit identity number.";
        }

        if (key == DocumentCatalog.HealthConclusionKey && !DocumentCatalog.HealthConclusions.Contains(text))
        {
            return "Select FIT or NOT_FIT. Do not enter medical details.";
        }

        return DateKeys.Contains(key) && ParseDate(text) is null ? "Enter the date as dd/mm/yyyy." : null;
    }

    public static IReadOnlyList<FlagDraft> Check(
        OnboardingDocument document, IEnumerable<OnboardingDocument> otherDocuments, string personName, DateOnly startDate, decimal threshold)
    {
        var flags = new List<FlagDraft>();
        var type = DocumentCatalog.Find(document.DocType);
        var others = otherDocuments.Where(d => d != document).ToList();

        foreach (var field in document.Fields)
        {
            var label = DocumentCatalog.Label(document.DocType, field.Key);
            var value = field.FinalValue;
            if (value is null)
            {
                if (type?.Fields.FirstOrDefault(f => f.Key == field.Key)?.Required == true)
                {
                    flags.Add(new FlagDraft(DocumentFlagKind.Missing, field.Key, $"{label} is missing."));
                }

                continue;
            }

            if (FormatError(field.Key, value) is not null)
            {
                flags.Add(new FlagDraft(DocumentFlagKind.Inconsistent, field.Key, $"{label} has an unexpected format."));
                continue;
            }

            if (field.Key == DocumentCatalog.FullName && !SameName(value, personName))
            {
                flags.Add(new FlagDraft(DocumentFlagKind.Inconsistent, field.Key, $"{label} differs from the name on the case."));
            }

            if (SharedKeys.Contains(field.Key) && others.FirstOrDefault(d => d.ValueOf(field.Key) is { } other && other != value) is { } related)
            {
                flags.Add(new FlagDraft(DocumentFlagKind.Inconsistent, field.Key,
                    $"{label} differs from the value on \"{DocumentCatalog.Name(related.DocType)}\".", related.Id));
            }

            if (field.Key == DocumentCatalog.ExpiryDate && ParseDate(value) < startDate.AddDays(ExpiryWarningDays))
            {
                flags.Add(new FlagDraft(DocumentFlagKind.Expired, field.Key, $"The document expires within {ExpiryWarningDays} days of the start date."));
            }

            if (field.Key == DocumentCatalog.ExamDate && ParseDate(value) < startDate.AddMonths(-HealthCheckValidMonths))
            {
                flags.Add(new FlagDraft(DocumentFlagKind.Expired, field.Key, $"The examination is more than {HealthCheckValidMonths} months before the start date."));
            }

            if (field is { IsIdentity: true, OcrValue: not null, ConfirmedBy: null }
                && (field.Confidence < threshold || (field.OcrValue != value && !SameName(field.OcrValue, value))))
            {
                flags.Add(new FlagDraft(DocumentFlagKind.CheckOriginal, field.Key, $"{label}: check the original."));
            }
        }

        return flags;
    }

    /// <summary>Compares names without case, diacritics and repeated spaces: OCR output often has none.</summary>
    public static bool SameName(string left, string right) => Fold(left) == Fold(right);

    private static DateOnly? ParseDate(string value) =>
        DateOnly.TryParseExact(value, DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date) ? date : null;

    /// <summary>Upper case without diacritics, with single spaces.</summary>
    public static string Fold(string value)
    {
        var letters = value.Normalize(NormalizationForm.FormD)
            .Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
            .Select(c => c is 'đ' or 'Đ' ? 'D' : char.ToUpperInvariant(c));
        return string.Join(' ', string.Concat(letters).Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries));
    }
}
