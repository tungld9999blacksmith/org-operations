using FluentValidation;
using HRM.Onboarding.Domain;
using HRM.Onboarding.Domain.Repositories;
using HRM.Onboarding.Infrastructure.Persistence;
using HRM.Onboarding.Interfaces;
using HRM.Platform.Abstractions.Endpoints;
using HRM.Platform.Persistence;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Onboarding;

/// <summary>Hai điểm vào duy nhất của module với host: đăng ký service và map route.</summary>
public static class OnboardingModule
{
    public static IServiceCollection AddOnboardingModule(this IServiceCollection services, IConfiguration configuration)
    {
        var assembly = typeof(OnboardingModule).Assembly;

        services.AddOptions<OnboardingOptions>()
            .Bind(configuration.GetSection(OnboardingOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Lịch làm việc dựng một lần từ cấu hình đã kiểm (múi giờ hợp lệ, giờ hạn HH:mm).
        services.AddSingleton(sp => WorkSchedule.From(sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<OnboardingOptions>>().Value));

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly, includeInternalTypes: true);
        services.AddModelAssembly(assembly);

        // Port của Domain → adapter Infrastructure (ADR-023, ADR-024).
        services.AddScoped<IProcessRepository, Infrastructure.Persistence.ProcessRepository>();
        return services;
    }

    public static IEndpointRouteBuilder MapOnboardingEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapEndpointsFromAssembly(typeof(OnboardingModule).Assembly);
        return app;
    }
}
