using HRM.Platform.Abstractions.Endpoints;
using HRM.Platform.Persistence;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.TeamsIntegration;

/// <summary>
/// Teams channel. The Teams sprint adds: AddAgentApplication (Microsoft 365 Agents SDK), Bot authentication (Entra ID),
/// MapPost("/api/messages") for the Bot Service, and handlers for message extensions / adaptive cards.
/// </summary>
public static class TeamsIntegrationModule
{
    public static IServiceCollection AddTeamsIntegrationModule(this IServiceCollection services)
    {
        var assembly = typeof(TeamsIntegrationModule).Assembly;

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddModelAssembly(assembly);
        return services;
    }

    public static IEndpointRouteBuilder MapTeamsIntegrationEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapEndpointsFromAssembly(typeof(TeamsIntegrationModule).Assembly);
        return app;
    }
}
