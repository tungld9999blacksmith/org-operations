using HRM.Organization.Infrastructure;
using HRM.Organization.Interfaces;
using HRM.Platform.Abstractions.Endpoints;
using HRM.Platform.Persistence;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Organization;

/// <summary>The module's only two entry points to the host: service registration and route mapping.</summary>
public static class OrganizationModule
{
    public static IServiceCollection AddOrganizationModule(this IServiceCollection services)
    {
        var assembly = typeof(OrganizationModule).Assembly;

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddModelAssembly(assembly);

        services.AddScoped<IOrganizationDirectory, OrganizationDirectory>();
        services.AddScoped<IEmploymentRecords, EmploymentRecords>();
        services.AddHostedService<DemoOrganizationSeeder>();
        return services;
    }

    public static IEndpointRouteBuilder MapOrganizationEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapEndpointsFromAssembly(typeof(OrganizationModule).Assembly);
        return app;
    }
}
