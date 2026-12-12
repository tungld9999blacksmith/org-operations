namespace HRM.Platform.Abstractions.Locking;

/// <summary>Distributed lock (Redis) for background jobs, so only one instance runs a job (ADR-015).</summary>
public interface IDistributedLock
{
    Task<IAsyncDisposable?> TryAcquireAsync(string key, TimeSpan expiry, CancellationToken cancellationToken = default);
}
