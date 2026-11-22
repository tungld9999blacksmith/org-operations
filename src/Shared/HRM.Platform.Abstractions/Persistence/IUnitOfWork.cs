namespace HRM.Platform.Abstractions.Persistence;

/// <summary>Lưu mọi thay đổi của request trong một transaction (TransactionBehavior gọi).</summary>
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
