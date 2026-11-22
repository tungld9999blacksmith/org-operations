using HRM.Platform.Abstractions.Persistence;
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

        foreach (var assembly in registry.Assemblies)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(assembly);
        }
    }
}
