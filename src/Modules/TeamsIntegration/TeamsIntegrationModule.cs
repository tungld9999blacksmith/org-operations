using HRM.Platform.Abstractions.Endpoints;
using HRM.Platform.Persistence;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.TeamsIntegration;

/// <summary>
/// Kênh Teams. Sprint Teams thêm: AddAgentApplication (Microsoft 365 Agents SDK), xác thực Bot (Entra ID),
/// MapPost("/api/messages") cho Bot Service, và handler cho message extension / adaptive card.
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
