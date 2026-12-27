using HRM.Platform.Abstractions.Persistence;
using HRM.Platform.Persistence.Audit;
using HRM.Platform.Persistence.Outbox;
using Microsoft.EntityFrameworkCore;
using Npgsql;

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
        modelBuilder.ApplyConfiguration(new AuditLogEntryConfiguration());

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
            throw new ConcurrencyException("Someone else has changed the data. Reload and try again.", ex);
        }
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation })
        {
            // Handlers check for duplicates first, so only two requests at the same moment get here.
            throw new ConcurrencyException("The same data was just saved by another request. Reload and try again.", ex);
        }
    }
}
