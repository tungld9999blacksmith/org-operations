namespace HRM.Platform.Abstractions.Endpoints;

/// <summary>Paging block of every list response (<c>PageMeta</c> in openapi.yaml).</summary>
public sealed record PageMeta(int Page, int PageSize, int TotalItems, int TotalPages)
{
    public static PageMeta Of(int page, int pageSize, int totalItems) =>
        new(page, pageSize, totalItems, pageSize == 0 ? 0 : (int)Math.Ceiling(totalItems / (double)pageSize));
}
