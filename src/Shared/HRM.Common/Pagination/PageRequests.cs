using HRM.Common.Filtering;
using HRM.Common.Sorting;

namespace HRM.Common.Pagination;

/// <summary>Page-number request. <paramref name="Page"/> starts at 1.</summary>
/// <param name="WithTotal">Run the extra <c>COUNT</c> query. Turn off for endless lists.</param>
public sealed record OffsetPageRequest(
    int Page = 1,
    int PageSize = 20,
    IReadOnlyList<FilterCondition>? Filters = null,
    IReadOnlyList<SortField>? OrderBy = null,
    bool WithTotal = true);

/// <summary>Keyset request: rows strictly after the sort-key values in <paramref name="After"/>.</summary>
/// <param name="After"><see cref="KeysetPage{T}.NextKey"/> of the previous page; <c>null</c> for the first page.</param>
public sealed record KeysetPageRequest(
    int Limit = 20,
    IReadOnlyDictionary<string, object?>? After = null,
    IReadOnlyList<FilterCondition>? Filters = null,
    IReadOnlyList<SortField>? OrderBy = null);

/// <summary>Cursor request. <paramref name="Cursor"/> is a token from <see cref="CursorPage{T}"/>; <c>null</c> for the first page.</summary>
public sealed record CursorPageRequest(
    int Limit = 20,
    string? Cursor = null,
    IReadOnlyList<FilterCondition>? Filters = null,
    IReadOnlyList<SortField>? OrderBy = null);
