using HRM.Platform.Abstractions.Persistence;
using HRM.Platform.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;

namespace HRM.Platform.Persistence;

/// <summary>The single DbContext (ADR-013). It declares no DbSet: modules use Set&lt;T&gt;() in their own repositories.</summary>
public sealed class HrmDbContext(DbContextOptions<HrmDbContext> options, ModelAssemblyRegistry registry)
    : DbContext(options), IUnitOfWork
{
    public const string Schema = "hrm";

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Schema);

        // Platform shared infrastructure (outbox, ADR-026) first, then each module's configuration.
        modelBuilder.ApplyConfiguration(new OutboxMessageConfiguration());

        foreach (var assembly in registry.Assemblies)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(assembly);
        }
    }

    /// <summary>Converts EF concurrency errors into platform errors so upper layers do not depend on EF.</summary>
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
