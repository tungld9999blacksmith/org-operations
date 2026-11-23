using System.Reflection;
using HRM.Platform.Abstractions.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;

namespace HRM.Platform.Persistence;

public static class PersistenceServiceCollectionExtensions
{
    /// <summary>Đăng ký HrmDbContext trên NpgsqlDataSource mà host đã đăng ký (Aspire: AddNpgsqlDataSource("hrm")).</summary>
    public static IServiceCollection AddHrmPersistence(this IServiceCollection services)
    {
        GetOrAddRegistry(services);
        services.AddDbContext<HrmDbContext>((sp, options) =>
            options.UseNpgsql(sp.GetRequiredService<NpgsqlDataSource>(), npgsql =>
                npgsql.MigrationsHistoryTable("__ef_migrations_history", HrmDbContext.Schema)));
        services.AddScoped<IUnitOfWork>(sp => sp.GetRequiredService<HrmDbContext>());
        return services;
    }

    /// <summary>Module gọi để HrmDbContext áp dụng cấu hình EF Core trong assembly của module.</summary>
    public static IServiceCollection AddModelAssembly(this IServiceCollection services, Assembly assembly)
    {
        GetOrAddRegistry(services).Add(assembly);
        return services;
    }

    private static ModelAssemblyRegistry GetOrAddRegistry(IServiceCollection services)
    {
        var registry = services
            .Where(d => d.ServiceType == typeof(ModelAssemblyRegistry))
            .Select(d => d.ImplementationInstance)
            .OfType<ModelAssemblyRegistry>()
            .FirstOrDefault();

        if (registry is null)
        {
            registry = new ModelAssemblyRegistry();
            services.AddSingleton(registry);
        }

        return registry;
    }
}
