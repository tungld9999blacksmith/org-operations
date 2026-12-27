using HRM.Notifications.Domain;
using HRM.Platform.Abstractions.Endpoints;
using HRM.Platform.Abstractions.Persistence;
using HRM.Platform.Abstractions.Security;
using HRM.Platform.Abstractions.Time;
using HRM.SharedKernel;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace HRM.Notifications.Features;

/// <summary>Role names that can receive role notifications. ICurrentUser can only answer "is in role", so the list is explicit.</summary>
internal static class NotificationRoles
{
    private static readonly string[] All =
        ["ONB_HR", "ONB_HR_ADMIN", "NEW_HIRE", "LINE_MANAGER", "BUDDY", "SUPPORT_STAFF", "SUPPORT_LEAD"];

    public static IReadOnlyList<string> Of(ICurrentUser user) => All.Where(user.IsInRole).ToList();
}

internal sealed class ListMyNotificationsEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/notifications",
                async (INotificationRepository repository, ICurrentUser user, CancellationToken cancellationToken,
                    bool unreadOnly = false, int page = 1, int pageSize = 20) =>
                {
                    var (safePage, safeSize) = (Math.Max(page, 1), Math.Clamp(pageSize, 1, 100));
                    var (items, total) = await repository.ListAsync(
                        user.UserId, NotificationRoles.Of(user), unreadOnly, safePage, safeSize, cancellationToken);
                    return new NotificationPageResponse(items.Select(NotificationResponse.From).ToList(), PageMeta.Of(safePage, safeSize, total));
                })
            .WithName("listMyNotifications")
            .WithTags("Notifications")
            .RequireAuthorization();
}

internal sealed class MarkNotificationReadEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/notifications/{notificationId:long}/read",
                async (long notificationId, INotificationRepository repository, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock,
                    CancellationToken cancellationToken) =>
                {
                    var notification = await repository.FindAsync(notificationId, user.UserId, NotificationRoles.Of(user), cancellationToken);
                    if (notification is null)
                    {
                        return Result<NotificationResponse>.Failure(ErrorCodes.ResourceNotFound,
                            new Error(ErrorCodes.ResourceNotFound, $"Notification not found: {notificationId}.")).ToHttpResult();
                    }

                    notification.MarkRead(user.UserId, clock.UtcNow);
                    await unitOfWork.SaveChangesAsync(cancellationToken);
                    return Result.Success(NotificationResponse.From(notification)).ToHttpResult();
                })
            .WithName("markNotificationRead")
            .WithTags("Notifications")
            .Produces<NotificationResponse>()
            .RequireAuthorization();
}

internal sealed record NotificationPageResponse(IReadOnlyList<NotificationResponse> Items, PageMeta Meta);

internal sealed record NotificationResponse(long Id, string Kind, string Title, string? Link, DateTimeOffset CreatedAt, bool Read)
{
    public static NotificationResponse From(Notification n) => new(n.Id, n.Kind, n.Title, n.Link, n.CreatedAt, n.ReadAt is not null);
}
