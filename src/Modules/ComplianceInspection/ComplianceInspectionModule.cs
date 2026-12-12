using HRM.Platform.Abstractions.Endpoints;
using HRM.Platform.Persistence;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.ComplianceInspection;

/// <summary>The module's only two entry points to the host: service registration and route mapping.</summary>
public static class ComplianceInspectionModule
{
    public static IServiceCollection AddComplianceInspectionModule(this IServiceCollection services)
    {
        var assembly = typeof(ComplianceInspectionModule).Assembly;

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddModelAssembly(assembly);

        // Register the module's port → adapter here, for example:
        // services.AddScoped<IProcessRepository, ProcessRepository>();
        return services;
    }

    public static IEndpointRouteBuilder MapComplianceInspectionEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapEndpointsFromAssembly(typeof(ComplianceInspectionModule).Assembly);
        return app;
    }
}
