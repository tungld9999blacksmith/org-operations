using System.Reflection;
using Microsoft.AspNetCore.Routing;

namespace HRM.Platform.Abstractions.Endpoints;

public static class EndpointRouteBuilderExtensions
{
    /// <summary>Tìm mọi lớp cài đặt <see cref="IEndpoint"/> trong assembly của module và map route.</summary>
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
