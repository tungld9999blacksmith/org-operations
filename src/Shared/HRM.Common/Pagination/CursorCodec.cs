using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using HRM.Common.Errors;

namespace HRM.Common.Pagination;

public enum CursorDirection
{
    Next,
    Prev,
}

/// <summary>Decoded cursor.</summary>
/// <param name="Values">Sort-key values of the anchor row, as invariant text (field name → value).</param>
/// <param name="SortKey">Fingerprint of the sort order the cursor was issued for (see <see cref="Sorting.SortField.Fingerprint"/>).</param>
public sealed record Cursor(IReadOnlyDictionary<string, string?> Values, CursorDirection Direction, string SortKey);

/// <summary>
/// Encodes a <see cref="Cursor"/> as URL-safe Base64 JSON without padding. Values are kept as invariant text and
/// converted back to each field's type by the repository, so UUIDs, dates and decimals round-trip exactly.
/// The token is opaque but not signed: never put data in it that the caller must not see.
/// </summary>
public static class CursorCodec
{
    public static string Encode(Cursor cursor)
    {
        var payload = new Payload(
            cursor.Values.OrderBy(p => p.Key, StringComparer.Ordinal).ToDictionary(p => p.Key, p => p.Value),
            cursor.Direction == CursorDirection.Next ? "next" : "prev",
            cursor.SortKey);

        var json = JsonSerializer.SerializeToUtf8Bytes(payload);
        return Convert.ToBase64String(json).TrimEnd('=').Replace('+', '-').Replace('/', '_');
    }

    public static Cursor Decode(string token)
    {
        try
        {
            var base64 = token.Replace('-', '+').Replace('_', '/');
            base64 += new string('=', (4 - base64.Length % 4) % 4);
            var payload = JsonSerializer.Deserialize<Payload>(Encoding.UTF8.GetString(Convert.FromBase64String(base64)));

            if (payload?.Values is null || payload.SortKey is null)
            {
                throw new InvalidCursorException("Malformed cursor");
            }

            var direction = payload.Direction switch
            {
                "next" => CursorDirection.Next,
                "prev" => CursorDirection.Prev,
                _ => throw new InvalidCursorException("Malformed cursor"),
            };

            return new Cursor(payload.Values, direction, payload.SortKey);
        }
        catch (Exception ex) when (ex is FormatException or JsonException or ArgumentException or DecoderFallbackException)
        {
            throw new InvalidCursorException("Malformed cursor", ex);
        }
    }

    private sealed record Payload(
        [property: JsonPropertyName("v")] Dictionary<string, string?>? Values,
        [property: JsonPropertyName("d")] string? Direction,
        [property: JsonPropertyName("s")] string? SortKey);
}
