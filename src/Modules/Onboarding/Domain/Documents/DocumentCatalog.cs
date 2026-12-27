namespace HRM.Onboarding.Domain.Documents;

/// <summary>
/// Documents a new hire submits. Proposed list (Q-04, <c>onboarding/03-ocr-ai-check.md</c> section 2); HR and Legal still have to confirm it.
/// </summary>
internal static class DocumentCatalog
{
    public const string FullName = "full_name";
    public const string IdNumber = "id_number";
    public const string DateOfBirth = "date_of_birth";
    public const string ExpiryDate = "expiry_date";
    public const string ExamDate = "exam_date";

    public static readonly IReadOnlyList<DocumentType> All =
    [
        new("CCCD", "Citizen identity card", Mandatory: true, Deferrable: false, OcrAllowed: true, CheckOriginal: true,
        [
            new(FullName, "Full name", IsIdentity: true),
            new(IdNumber, "Identity number", IsIdentity: true),
            new(DateOfBirth, "Date of birth", IsIdentity: true),
            new("address", "Permanent address"),
            new(ExpiryDate, "Expiry date", Required: false),
        ]),
        new("RESUME", "Curriculum vitae", Mandatory: true, Deferrable: true, OcrAllowed: true, CheckOriginal: true,
        [
            new(FullName, "Full name", IsIdentity: true),
            new(DateOfBirth, "Date of birth", IsIdentity: true),
        ]),
        new("DIPLOMA", "Highest diploma", Mandatory: true, Deferrable: true, OcrAllowed: true, CheckOriginal: true,
        [
            new(FullName, "Full name", IsIdentity: true),
            new(DateOfBirth, "Date of birth", IsIdentity: true, Required: false),
            new("major", "Major"),
            new("graduation_year", "Graduation year"),
        ]),
        new("BIRTH_CERTIFICATE", "Birth certificate", Mandatory: true, Deferrable: true, OcrAllowed: true, CheckOriginal: true,
        [
            new(FullName, "Full name", IsIdentity: true),
            new(DateOfBirth, "Date of birth", IsIdentity: true),
        ]),
        // BR-DOC-09: only the conclusion is stored, typed by hand; the image never goes to OCR or AI.
        new("HEALTH_CHECK", "Health certificate", Mandatory: true, Deferrable: true, OcrAllowed: false, CheckOriginal: true,
        [
            new(ExamDate, "Examination date"),
            new(HealthConclusionKey, "Fit for work"),
        ]),
        new("PHOTO", "ID photo", Mandatory: true, Deferrable: false, OcrAllowed: false, CheckOriginal: false, []),
        new("BANK_ACCOUNT", "Bank account", Mandatory: true, Deferrable: true, OcrAllowed: true, CheckOriginal: false,
        [
            new("account_holder", "Account holder"),
            new("account_number", "Account number", IsIdentity: true),
            new("bank_name", "Bank"),
        ]),
        new("CERTIFICATE", "Professional certificate", Mandatory: false, Deferrable: true, OcrAllowed: true, CheckOriginal: true,
            [new(FullName, "Full name", IsIdentity: true), new(ExpiryDate, "Expiry date", Required: false)]),
        new("SOCIAL_INSURANCE", "Social insurance number", Mandatory: false, Deferrable: true, OcrAllowed: true, CheckOriginal: false,
            [new("social_insurance_number", "Social insurance number", IsIdentity: true)]),
        new("TAX_CODE", "Personal tax code", Mandatory: false, Deferrable: true, OcrAllowed: true, CheckOriginal: false,
            [new("tax_code", "Tax code", IsIdentity: true)]),
        new("PREVIOUS_RESIGNATION", "Resignation decision of the previous employer", Mandatory: false, Deferrable: true, OcrAllowed: true, CheckOriginal: true, []),
        new("DEPENDANT", "Dependant documents", Mandatory: false, Deferrable: true, OcrAllowed: true, CheckOriginal: true, []),
    ];

    public const string HealthConclusionKey = "health_conclusion";
    public static readonly string[] HealthConclusions = ["FIT", "NOT_FIT"];

    public static IReadOnlyList<DocumentType> Mandatory { get; } = All.Where(d => d.Mandatory).ToList();

    public static DocumentType? Find(string? code) => All.FirstOrDefault(d => d.Code == code);

    public static string Name(string code) => Find(code)?.Name ?? code;

    public static string Label(string code, string fieldKey) => Find(code)?.Fields.FirstOrDefault(f => f.Key == fieldKey)?.Label ?? fieldKey;
}

/// <param name="CheckOriginal">HR Admin compares the hard copy with the upload (BR-DOC-05).</param>
internal sealed record DocumentType(
    string Code, string Name, bool Mandatory, bool Deferrable, bool OcrAllowed, bool CheckOriginal, IReadOnlyList<DocumentFieldType> Fields);

internal sealed record DocumentFieldType(string Key, string Label, bool IsIdentity = false, bool Required = true);
