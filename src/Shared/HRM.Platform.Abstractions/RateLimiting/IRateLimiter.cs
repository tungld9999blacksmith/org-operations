namespace HRM.Platform.Abstractions.RateLimiting;

/// <summary>Giới hạn tần suất theo định danh (người dùng, IP, tích hợp). Adapter: Redis (cửa sổ cố định, atomic bằng Lua).</summary>
public interface IRateLimiter
{
    /// <summary>Thử lấy <paramref name="permits"/> lượt trong cửa sổ <paramref name="window"/> cho <paramref name="identity"/>.</summary>
    Task<RateLimitResult> TryAcquireAsync(
        string policy,
        string identity,
        int limit,
        TimeSpan window,
        int permits = 1,
        CancellationToken cancellationToken = default);
}

/// <param name="Allowed">Còn quota thì true.</param>
/// <param name="Remaining">Số lượt còn lại trong cửa sổ hiện tại (dùng cho header X-RateLimit-Remaining).</param>
/// <param name="RetryAfter">Thời gian chờ đến khi cửa sổ reset (dùng cho header Retry-After khi bị chặn).</param>
public sealed record RateLimitResult(bool Allowed, int Remaining, TimeSpan RetryAfter);
