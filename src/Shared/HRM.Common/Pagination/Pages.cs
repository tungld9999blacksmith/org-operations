namespace HRM.Common.Pagination;

// Three strategies:
// - Offset (OffsetPage): page / pageSize → LIMIT/OFFSET. Can jump to page N and report a total; slow on deep
//   pages and unstable when rows are inserted between requests.
// - Keyset (KeysetPage): the caller passes the sort-key values of the last row it saw
//   (After = { "CreatedAt": ..., "Id": ... }) and gets the rows strictly after it. Fast at any depth; the keys
//   are visible to the caller.
// - Cursor (CursorPage): keyset pagination wrapped in an opaque, URL-safe token that also carries the direction,
//   so the client can walk forward (NextCursor) and backward (PrevCursor).

/// <summary>Page-number pagination result. <see cref="Page"/> starts at 1.</summary>
/// <param name="Total">Number of matching rows; <c>null</c> when the count was skipped.</param>
public sealed record OffsetPage<T>(IReadOnlyList<T> Items, int Page, int PageSize, int? Total = null)
{
    public int? TotalPages => Total is { } total ? (total + PageSize - 1) / PageSize : null;

    public bool? HasNext => Total is { } total ? (long)Page * PageSize < total : null;

    public bool HasPrevious => Page > 1;

    public OffsetPage<TOut> Map<TOut>(Func<T, TOut> map) => new(Items.Select(map).ToList(), Page, PageSize, Total);
}

/// <summary>Keyset pagination result.</summary>
/// <param name="NextKey">Sort-key values of the last item; pass back as <c>After</c> for the next page.</param>
public sealed record KeysetPage<T>(
    IReadOnlyList<T> Items,
    int Limit,
    bool HasNext,
    IReadOnlyDictionary<string, object?>? NextKey = null)
{
    public KeysetPage<TOut> Map<TOut>(Func<T, TOut> map) => new(Items.Select(map).ToList(), Limit, HasNext, NextKey);
}

/// <summary>Bidirectional cursor pagination result with opaque tokens.</summary>
public sealed record CursorPage<T>(
    IReadOnlyList<T> Items,
    int Limit,
    bool HasNext,
    bool HasPrevious,
    string? NextCursor = null,
    string? PrevCursor = null)
{
    public CursorPage<TOut> Map<TOut>(Func<T, TOut> map) =>
        new(Items.Select(map).ToList(), Limit, HasNext, HasPrevious, NextCursor, PrevCursor);
}
