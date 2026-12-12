namespace HRM.Platform.Abstractions.Persistence;

/// <summary>Saves all changes of the request in one transaction (called by TransactionBehavior).</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
