using HRM.Notifications.Domain;
using HRM.Notifications.Infrastructure;
using HRM.Notifications.Interfaces;
using HRM.Platform.Abstractions.Endpoints;
using HRM.Platform.Persistence;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;

namespace HRM.Notifications;

/// <summary>The module's only two entry points to the host: service registration and route mapping.</summary>
public static class NotificationsModule
{
    public static IServiceCollection AddNotificationsModule(this IServiceCollection services)
    {
        var assembly = typeof(NotificationsModule).Assembly;

        services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(assembly));
        services.AddModelAssembly(assembly);

        services.AddScoped<NotificationStore>();
        services.AddScoped<INotifier>(sp => sp.GetRequiredService<NotificationStore>());
        services.AddScoped<INotificationRepository>(sp => sp.GetRequiredService<NotificationStore>());
        return services;
    }

    public static IEndpointRouteBuilder MapNotificationsEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapEndpointsFromAssembly(typeof(NotificationsModule).Assembly);
        return app;
    }
}
