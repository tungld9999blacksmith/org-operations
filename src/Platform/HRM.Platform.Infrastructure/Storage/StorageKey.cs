using System.Text.RegularExpressions;

namespace HRM.Platform.Infrastructure.Storage;

/// <summary>
/// Khoá tệp: <c>yyyy/MM/&lt;32 ký tự hex&gt;.&lt;đuôi&gt;</c>. Tên gốc do người dùng nhập không dùng làm khoá,
/// nên không có path traversal và không lộ tên file. Chỉ giữ đuôi an toàn để trả về đúng loại tệp.
/// </summary>
internal static partial class StorageKey
{
    public static string Create(string originalFileName, DateTimeOffset now)
    {
        var extension = Path.GetExtension(originalFileName).ToLowerInvariant();
        var safe = new string(extension.Where(c => c is >= 'a' and <= 'z' or >= '0' and <= '9').Take(10).ToArray());
        var suffix = safe.Length > 0 ? "." + safe : "";
        return $"{now:yyyy}/{now:MM}/{Guid.NewGuid():N}{suffix}";
    }

    public static void Validate(string fileKey)
    {
        if (!KeyPattern().IsMatch(fileKey))
        {
            throw new ArgumentException("Khoá tệp không hợp lệ.", nameof(fileKey));
        }
    }

    [GeneratedRegex(@"^\d{4}/\d{2}/[0-9a-f]{32}(\.[a-z0-9]{1,10})?$")]
    private static partial Regex KeyPattern();
}
