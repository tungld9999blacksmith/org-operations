using HRM.SharedKernel;

namespace HRM.Notifications.Domain;

internal sealed class Notification : Entity
{
    public const int MaxTitleLength = 300;

    private Notification() { }

    internal Notification(long? userId, string? role, string kind, string title, string? link, DateTimeOffset now)
    {
        UserId = userId;
        Role = role;
        Kind = kind;
        Title = title.Length > MaxTitleLength ? title[..MaxTitleLength] : title;
        Link = link;
        CreatedAt = now;
    }

    public long? UserId { get; private set; }
    public string? Role { get; private set; }
    public string Kind { get; private set; } = string.Empty;
    public string Title { get; private set; } = string.Empty;
    public string? Link { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset? ReadAt { get; private set; }
    public long? ReadBy { get; private set; }

    internal void MarkRead(long userId, DateTimeOffset now)
    {
        ReadAt ??= now;
        ReadBy ??= userId;
    }
}
