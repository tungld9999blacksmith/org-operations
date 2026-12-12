using System.Reflection;
using Microsoft.AspNetCore.Routing;

namespace HRM.Platform.Abstractions.Endpoints;

public static class EndpointRouteBuilderExtensions
{
    /// <summary>Finds every class implementing <see cref="IEndpoint"/> in the module's assembly and maps its routes.</summary>
    public static IEndpointRouteBuilder MapEndpointsFromAssembly(this IEndpointRouteBuilder app, Assembly assembly)
    {
        var endpointTypes = assembly.GetTypes()
            .Where(t => t is { IsAbstract: false, IsInterface: false } && typeof(IEndpoint).IsAssignableFrom(t));

        foreach (var type in endpointTypes)
        {
            var endpoint = (IEndpoint)Activator.CreateInstance(type, nonPublic: true)!;
            endpoint.Map(app);
        }

        return app;
    }
}
