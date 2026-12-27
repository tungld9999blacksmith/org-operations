using HRM.Assets.Infrastructure;
using HRM.Assets.Interfaces;
using HRM.Platform.Abstractions.Endpoints;
using HRM.Platform.Persistence;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Assets;

/// <summary>The module's only two entry points to the host: service registration and route mapping.</summary>
public static class AssetsModule
{
    public static IServiceCollection AddAssetsModule(this IServiceCollection services)
    {
        var assembly = typeof(AssetsModule).Assembly;

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddModelAssembly(assembly);

        services.AddScoped<IAssetLedger, AssetLedger>();
        return services;
    }

    public static IEndpointRouteBuilder MapAssetsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapEndpointsFromAssembly(typeof(AssetsModule).Assembly);
        return app;
    }
}
