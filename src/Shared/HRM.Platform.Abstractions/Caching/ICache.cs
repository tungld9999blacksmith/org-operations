namespace HRM.Platform.Abstractions.Caching;

/// <summary>
/// Cache phía Redis (ADR-021): chỉ là bản sao, không là nguồn chuẩn. Redis lỗi thì mọi thao tác đọc
/// coi như miss và quay về CSDL; không bao giờ ném lỗi Redis lên tầng nghiệp vụ.
/// </summary>
public interface ICache
{
    Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default);

    Task SetAsync<T>(string key, T value, TimeSpan ttl, CancellationToken cancellationToken = default);

    Task RemoveAsync(string key, CancellationToken cancellationToken = default);

    /// <summary>Đọc cache; miss thì gọi <paramref name="factory"/> và ghi lại với TTL có jitter (chống tuyết lở cache).</summary>
    Task<T> GetOrSetAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> factory,
        TimeSpan ttl,
        CancellationToken cancellationToken = default);
}
