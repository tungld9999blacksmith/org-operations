using HRM.Platform.Abstractions.Persistence;
using HRM.Platform.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;

namespace HRM.Platform.Persistence;

/// <summary>DbContext duy nhất (ADR-013). Không khai báo DbSet: module dùng Set&lt;T&gt;() trong repository của mình.</summary>
public sealed class HrmDbContext(DbContextOptions<HrmDbContext> options, ModelAssemblyRegistry registry)
    : DbContext(options), IUnitOfWork
{
    public const string Schema = "hrm";

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        // Hạ tầng dùng chung của platform (outbox, ADR-026) rồi đến cấu hình của từng module.
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());

        foreach (var assembly in registry.Assemblies)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(assembly);
        }
    }

    /// <summary>Đổi lỗi concurrency của EF thành lỗi của platform để tầng trên không phụ thuộc EF.</summary>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            throw new ConcurrencyException("Dữ liệu đã được thay đổi bởi người khác. Tải lại và thử lại.", ex);
        }
    }
}
