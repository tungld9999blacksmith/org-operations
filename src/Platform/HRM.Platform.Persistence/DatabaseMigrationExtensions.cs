using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Platform.Persistence;

public static class DatabaseMigrationExtensions
{
    /// <summary>
    /// Applies EF Core migrations at startup (Database:MigrateOnStartup). A single API process (ADR-015)
    /// so no separate migration tool is needed. Turn it off in environments that have their own DBA process.
    /// </summary>
    public static async Task ApplyHrmMigrationsAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<HrmDbContext>();
        await db.Database.MigrateAsync(cancellationToken);
    }
}
