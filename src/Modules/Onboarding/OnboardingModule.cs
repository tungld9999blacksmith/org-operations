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

using HRM.Onboarding.Common.Documents;
using HRM.Onboarding.Common.Email;
using HRM.Onboarding.Jobs;
using HRM.Platform.Infrastructure.Messaging;
using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding;

/// <summary>The module's only two entry points to the host: service registration and route mapping.</summary>
public static class OnboardingModule
{
    public static IServiceCollection AddOnboardingModule(this IServiceCollection services, IConfiguration configuration)
    {
        var assembly = typeof(OnboardingModule).Assembly;

        services.AddOptions<OnboardingOptions>()
            .Bind(configuration.GetSection(OnboardingOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // The work schedule is built once from validated configuration (valid time zone, deadline time HH:mm).
        services.AddSingleton(sp => WorkSchedule.From(sp.GetRequiredService<Microsoft.Extensions.Options.IOptions<OnboardingOptions>>().Value));

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly, includeInternalTypes: true);
        services.AddModelAssembly(assembly);

        // Domain port → Infrastructure adapter (ADR-023, ADR-024).
        services.AddScoped<IProcessRepository, Infrastructure.Persistence.ProcessRepository>();
        services.AddScoped<ITemplateRepository, Infrastructure.Persistence.TemplateRepository>();
        services.AddScoped<ICaseRecordRepository, Infrastructure.Persistence.CaseRecordRepository>();
        services.AddScoped<IProcessRecordRepository, Infrastructure.Persistence.ProcessRecordRepository>();

        services.AddScoped<IOnboardingPeople, OnboardingPeople>();

        // Shared by several slices.
        services.AddScoped<NameBookFactory>();
        services.AddScoped<ResponseBuilder>();
        services.AddScoped<StepTickets>();
        services.AddScoped<StepOwnership>();
        services.AddScoped<CaseAccess>();
        services.AddScoped<CaseItems>();
        services.AddScoped<CaseDetails>();
        services.AddScoped<PortalHome>();
        services.AddScoped<SessionAccess>();
        services.AddScoped<DocumentReader>();
        services.AddScoped<DocumentReviewAccess>();
        services.AddScoped<MailComposer>();
        services.AddScoped<IStepTicketCallback, StepTicketCallback>();

        services.AddIntegrationEventHandler<TicketEmailRequested, TicketEmailRequestedHandler>();
        services.AddIntegrationEventHandler<OnboardingMailQueued, OnboardingMailQueuedHandler>();
        services.AddIntegrationEventHandler<DocumentOcrRequested, DocumentOcrRequestedHandler>();

        services.AddScoped<ReminderRun>();
        services.AddHostedService<ReminderJob>();
        return services;
    }

    public static IEndpointRouteBuilder MapOnboardingEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapEndpointsFromAssembly(typeof(OnboardingModule).Assembly);
        return app;
    }
}
