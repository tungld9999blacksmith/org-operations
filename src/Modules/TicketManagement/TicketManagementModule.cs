using HRM.Platform.Abstractions.Endpoints;
using HRM.Platform.Persistence;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.TicketManagement;

/// <summary>The module's only two entry points to the host: service registration and route mapping.</summary>
public static class TicketManagementModule
{
    public static IServiceCollection AddTicketManagementModule(this IServiceCollection services)
    {
        var assembly = typeof(TicketManagementModule).Assembly;

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddModelAssembly(assembly);

        // Register the module's port → adapter here, for example:
        // services.AddScoped<IProcessRepository, ProcessRepository>();
        return services;
    }

    public static IEndpointRouteBuilder MapTicketManagementEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapEndpointsFromAssembly(typeof(TicketManagementModule).Assembly);
        return app;
    }
}
