using HRM.Platform.Abstractions.Endpoints;
using HRM.Platform.Persistence;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.IdentityAccess;

/// <summary>Hai điểm vào duy nhất của module với host: đăng ký service và map route.</summary>
public static class IdentityAccessModule
{
    public static IServiceCollection AddIdentityAccessModule(this IServiceCollection services)
    {
        var assembly = typeof(IdentityAccessModule).Assembly;

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddModelAssembly(assembly);

        // Đăng ký port → adapter của module tại đây, ví dụ:
        // services.AddScoped<IProcessRepository, ProcessRepository>();
        return services;
    }

    public static IEndpointRouteBuilder MapIdentityAccessEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapEndpointsFromAssembly(typeof(IdentityAccessModule).Assembly);
        return app;
    }
}
