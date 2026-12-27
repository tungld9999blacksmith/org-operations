namespace HRM.Notifications.Domain;

internal interface INotificationRepository
{
    Task<(IReadOnlyList<Notification> Items, int Total)> ListAsync(
        long userId, IReadOnlyList<string> roles, bool unreadOnly, int page, int pageSize, CancellationToken cancellationToken);

    /// <summary>Null when it does not exist or is addressed to someone else.</summary>
    Task<Notification?> FindAsync(long id, long userId, IReadOnlyList<string> roles, CancellationToken cancellationToken);
}
