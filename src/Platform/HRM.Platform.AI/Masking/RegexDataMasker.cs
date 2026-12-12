using System.Text.RegularExpressions;
using HRM.Platform.Abstractions.AI;

namespace HRM.Platform.AI.Masking;

/// <summary>
/// Default masker: email, phone numbers, long digit sequences (national ID, account numbers). Sprint 4 adds a dictionary of person names
/// and blocks health-related keywords per the AI-ONB-002 test set.
/// </summary>
internal sealed partial class RegexDataMasker : IDataMasker
{
    public string? Mask(string text)
    {
        var masked = EmailRegex().Replace(text, "[EMAIL]");
        masked = LongNumberRegex().Replace(masked, "[SỐ]");
        masked = PhoneRegex().Replace(masked, "[ĐIỆN_THOẠI]");
        return masked;
    }

    [GeneratedRegex(@"[\w.+-]+@[\w-]+\.[\w.-]+")]
    private static partial Regex EmailRegex();

    [GeneratedRegex(@"\b\d{9,}\b")]
    private static partial Regex LongNumberRegex();

    [GeneratedRegex(@"(\+84|0)\d[\d .-]{7,12}\d")]
    private static partial Regex PhoneRegex();
}
