namespace HRM.Common.Sorting;

/// <summary>One sort key. <c>"createdAt"</c> is ascending, <c>"-createdAt"</c> is descending.</summary>
public sealed record SortField(string Field, bool Descending = false)
{
    public static SortField Asc(string field) => new(field);

    public static SortField Desc(string field) => new(field, Descending: true);

    /// <summary><c>"createdAt"</c> / <c>"+createdAt"</c> → ascending, <c>"-createdAt"</c> → descending.</summary>
    public static SortField Parse(string spec)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(spec);
        spec = spec.Trim();
        return spec[0] switch
        {
            '-' => new SortField(spec[1..].Trim(), Descending: true),
            '+' => new SortField(spec[1..].Trim()),
            _ => new SortField(spec),
        };
    }

    /// <summary>Parses a comma-separated list: <c>"-createdAt,name"</c>. Empty or <c>null</c> gives an empty list.</summary>
    public static IReadOnlyList<SortField> ParseList(string? specs) =>
        string.IsNullOrWhiteSpace(specs)
            ? []
            : specs.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
                .Select(Parse)
                .ToList();

    /// <summary>Text form, used as the sort-order fingerprint of a cursor: <c>"-CreatedAt,Id"</c>.</summary>
    public static string Fingerprint(IEnumerable<SortField> fields) =>
        string.Join(',', fields.Select(f => (f.Descending ? "-" : string.Empty) + f.Field));

    public override string ToString() => (Descending ? "-" : string.Empty) + Field;
}
