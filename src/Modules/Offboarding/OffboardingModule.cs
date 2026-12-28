using HRM.Offboarding.Common.Email;
using HRM.Offboarding.Infrastructure.Persistence;
using HRM.Offboarding.Interfaces;
using HRM.Offboarding.Jobs;
using HRM.Platform.Infrastructure.Messaging;
using HRM.Platform.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace HRM.Offboarding;

/// <summary>The module's only two entry points to the host: service registration and route mapping.</summary>
public static class OffboardingModule
{
    public static IServiceCollection AddOffboardingModule(this IServiceCollection services, IConfiguration configuration)
    {
        var assembly = typeof(OffboardingModule).Assembly;

        services.AddOptions<OffboardingOptions>()
            .Bind(configuration.GetSection(OffboardingOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Built once from validated configuration (time zone, HH:mm times).
        services.AddSingleton(sp => OffboardingSchedule.From(sp.GetRequiredService<IOptions<OffboardingOptions>>().Value));
        services.AddSingleton<AnswerCipher>();

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly, includeInternalTypes: true);
        services.AddModelAssembly(assembly);

        // Domain port → Infrastructure adapter (ADR-023, ADR-024).
        services.AddScoped<IOffboardingRepository, OffboardingRepository>();
        services.AddScoped<IResignationRepository, ResignationRepository>();
        services.AddScoped<IRecordRepository, RecordRepository>();

        // Shared by several slices.
        services.AddScoped<NameBookFactory>();
        services.AddScoped<ResponseBuilder>();
        services.AddScoped<ResignationView>();
        services.AddScoped<ReturnViews>();
        services.AddScoped<LibraryViews>();
        services.AddScoped<HandoverLists>();
        services.AddScoped<CaseScope>();
        services.AddScoped<CaseNotices>();
        services.AddScoped<Departments>();
        services.AddScoped<LeaverDrafts>();
        services.AddScoped<AssigneeRefs>();
        services.AddScoped<StepTickets>();
        services.AddScoped<StepOwnership>();
        services.AddScoped<RecoveryPlanner>();
        services.AddScoped<RecordRescheduler>();
        services.AddScoped<SettlementCalculator>();
        services.AddScoped<DocumentWriter>();
        services.AddScoped<TrackerBuilder>();
        services.AddScoped<IStepTicketCallback, StepTicketCallback>();

        services.AddIntegrationEventHandler<OffboardingEmailRequested, OffboardingEmailRequestedHandler>();

        services.AddScoped<OffboardingRun>();
        services.AddHostedService<OffboardingJob>();
        return services;
    }

    public static IEndpointRouteBuilder MapOffboardingEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapEndpointsFromAssembly(typeof(OffboardingModule).Assembly);
        return app;
    }
}
