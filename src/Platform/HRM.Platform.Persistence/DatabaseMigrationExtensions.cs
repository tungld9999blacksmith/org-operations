using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Platform.Persistence;

public static class DatabaseMigrationExtensions
{
    /// <summary>
    /// Áp migration EF Core khi khởi động (Database:MigrateOnStartup). Một tiến trình API duy nhất (ADR-015)
    /// nên không cần công cụ migration riêng. Tắt ở môi trường có quy trình DBA riêng.
    /// </summary>
    public static async Task ApplyHrmMigrationsAsync(this IServiceProvider services, CancellationToken cancellationToken = default)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<HrmDbContext>();
        await db.Database.MigrateAsync(cancellationToken);
    }
}
