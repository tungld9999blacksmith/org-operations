using System.Text.RegularExpressions;
using HRM.Platform.Abstractions.AI;

namespace HRM.Platform.AI.Masking;

/// <summary>
/// Bộ che mặc định: email, số điện thoại, dãy số dài (CCCD, tài khoản). Sprint 4 bổ sung từ điển tên người
/// và chặn từ khoá sức khoẻ theo bộ mẫu kiểm thử AI-ONB-002.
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
