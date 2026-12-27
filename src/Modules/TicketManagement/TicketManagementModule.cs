using HRM.Platform.Persistence;
using HRM.TicketManagement.Infrastructure.Persistence;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace HRM.TicketManagement;

/// <summary>TicketManagement module: work tickets. The host calls AddTicketManagementModule once.</summary>
public static class TicketManagementModule
{
    public static IServiceCollection AddTicketManagementModule(this IServiceCollection services, IConfiguration configuration)
    {
        var assembly = typeof(TicketManagementModule).Assembly;

        services.AddOptions<TicketsOptions>()
            .Bind(configuration.GetSection(TicketsOptions.SectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();
        services.AddSingleton(sp => TicketClock.From(sp.GetRequiredService<IOptions<TicketsOptions>>().Value));

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddValidatorsFromAssembly(assembly, includeInternalTypes: true);
        services.AddModelAssembly(assembly);

        services.AddScoped<IExecutionTicketRepository, ExecutionTicketRepository>();
        services.AddScoped<IExecutionTickets, TicketService>();
        services.AddScoped<TicketViews>();
        services.AddScoped<ITicketViews>(sp => sp.GetRequiredService<TicketViews>());
        services.AddScoped<TicketScope>();
        services.AddScoped<TicketWorkflow>();
        return services;
    }

    public static IEndpointRouteBuilder MapTicketManagementEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapEndpointsFromAssembly(typeof(TicketManagementModule).Assembly);
        return app;
    }
}
