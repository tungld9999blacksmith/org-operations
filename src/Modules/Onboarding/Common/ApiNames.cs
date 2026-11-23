using System.Text;

namespace HRM.Onboarding.Common;

/// <summary>
/// Đổi qua lại giữa tên enum C# (PascalCase) và tên trong API (SNAKE_UPPER, ví dụ <c>NewHire</c> ↔ <c>NEW_HIRE</c>).
/// Dùng cho tham số truy vấn dạng chuỗi; phần thân JSON do <c>JsonStringEnumConverter</c> xử lý.
/// </summary>
internal static class ApiNames
{
    public static bool TryParse<T>(string? apiName, out T value) where T : struct, Enum
    {
        foreach (var candidate in Enum.GetValues<T>())
        {
            if (string.Equals(ToApiName(candidate), apiName, StringComparison.OrdinalIgnoreCase))
            {
                value = candidate;
                return true;
            }
        }

        value = default;
        return false;
    }

    public static string ToApiName<T>(T value) where T : Enum
    {
        var name = value.ToString();
        var builder = new StringBuilder(name.Length + 4);
        for (var i = 0; i < name.Length; i++)
        {
            var c = name[i];
            if (i > 0 && char.IsUpper(c))
            {
                builder.Append('_');
            }

            builder.Append(char.ToUpperInvariant(c));
        }

        return builder.ToString();
    }
}
