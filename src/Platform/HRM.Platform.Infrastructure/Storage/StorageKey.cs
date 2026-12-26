using System.Text.RegularExpressions;

namespace HRM.Platform.Infrastructure.Storage;

/// <summary>
/// File key: <c>yyyy/MM/&lt;32 hex characters&gt;.&lt;extension&gt;</c>. The user-supplied original name is not used as the key,
/// so there is no path traversal and the file name is not exposed. Only a safe extension is kept so the correct file type is returned.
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
            throw new ArgumentException("The file key is not valid.", nameof(fileKey));
        }
    }

    [GeneratedRegex(@"^\d{4}/\d{2}/[0-9a-f]{32}(\.[a-z0-9]{1,10})?$")]
    private static partial Regex KeyPattern();
}
