using HRM.Platform.Abstractions.Endpoints;
using HRM.Platform.Persistence;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.ComplianceInspection;

/// <summary>Hai điểm vào duy nhất của module với host: đăng ký service và map route.</summary>
public static class ComplianceInspectionModule
{
    public static IServiceCollection AddComplianceInspectionModule(this IServiceCollection services)
    {
        var assembly = typeof(ComplianceInspectionModule).Assembly;

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddModelAssembly(assembly);

        // Đăng ký port → adapter của module tại đây, ví dụ:
        // services.AddScoped<IProcessRepository, ProcessRepository>();
        return services;
    }

    public static IEndpointRouteBuilder MapComplianceInspectionEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapEndpointsFromAssembly(typeof(ComplianceInspectionModule).Assembly);
        return app;
    }
}
