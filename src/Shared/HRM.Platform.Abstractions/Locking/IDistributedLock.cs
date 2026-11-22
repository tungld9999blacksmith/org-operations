namespace HRM.Platform.Abstractions.Locking;

/// <summary>Khoá phân tán (Redis) cho job nền, để chỉ một instance chạy một job (ADR-015).</summary>
public interface IDistributedLock
{
    Task<IAsyncDisposable?> TryAcquireAsync(string key, TimeSpan expiry, CancellationToken cancellationToken = default);
}
