namespace HRM.Platform.Abstractions.RateLimiting;

/// <summary>Rate limit per identity (user, IP, integration). Adapter: Redis (fixed window, atomic via Lua).</summary>
public interface IRateLimiter
{
    /// <summary>Tries to take <paramref name="permits"/> permits in <paramref name="window"/> for <paramref name="identity"/>.</summary>
    Task<RateLimitResult> TryAcquireAsync(
        string policy,
        string identity,
        int limit,
        TimeSpan window,
        int permits = 1,
        CancellationToken cancellationToken = default);
}

/// <param name="Allowed">True while quota remains.</param>
/// <param name="Remaining">Remaining quota in the current window (used for the X-RateLimit-Remaining header).</param>
/// <param name="RetryAfter">Time to wait until the window resets (used for the Retry-After header when blocked).</param>
public sealed record RateLimitResult(bool Allowed, int Remaining, TimeSpan RetryAfter);
