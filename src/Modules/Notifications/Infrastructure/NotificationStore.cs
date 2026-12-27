using HRM.Notifications.Domain;
using HRM.Notifications.Interfaces;
using HRM.Platform.Abstractions.Time;
using HRM.Platform.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Notifications.Infrastructure;

internal sealed class NotificationStore(HrmDbContext db, IClock clock) : INotifier, INotificationRepository
{
    public void ToUser(long userId, string kind, string title, string? link = null) =>
        db.Add(new Notification(userId, null, kind, title, link, clock.UtcNow));

    public void ToRole(string role, string kind, string title, string? link = null) =>
        db.Add(new Notification(null, role, kind, title, link, clock.UtcNow));

    public async Task<(IReadOnlyList<Notification> Items, int Total)> ListAsync(
        long userId, IReadOnlyList<string> roles, bool unreadOnly, int page, int pageSize, CancellationToken cancellationToken)
    {
        var query = Visible(userId, roles).AsNoTracking().Where(n => !unreadOnly || n.ReadAt == null);
        var total = await query.CountAsync(cancellationToken);
        var items = await query.OrderByDescending(n => n.Id).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync(cancellationToken);
        return (items, total);
    }

    public Task<Notification?> FindAsync(long id, long userId, IReadOnlyList<string> roles, CancellationToken cancellationToken) =>
        Visible(userId, roles).FirstOrDefaultAsync(n => n.Id == id, cancellationToken);

    private IQueryable<Notification> Visible(long userId, IReadOnlyList<string> roles) =>
        db.Set<Notification>().Where(n => n.UserId == userId || (n.Role != null && roles.Contains(n.Role)));
}

internal sealed class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("ntf_notification", t => t.HasCheckConstraint("ck_ntf_notification_target", "(user_id IS NULL) <> (role IS NULL)"));
        builder.HasKey(n => n.Id);
        builder.Property(n => n.Id).HasColumnName("id").UseIdentityByDefaultColumn();
        builder.Property(n => n.UserId).HasColumnName("user_id");
        builder.Property(n => n.Role).HasColumnName("role").HasMaxLength(40);
        builder.Property(n => n.Kind).HasColumnName("kind").HasMaxLength(40).IsRequired();
        builder.Property(n => n.Title).HasColumnName("title").HasMaxLength(Notification.MaxTitleLength).IsRequired();
        builder.Property(n => n.Link).HasColumnName("link").HasMaxLength(300);
        builder.Property(n => n.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(n => n.ReadAt).HasColumnName("read_at");
        builder.Property(n => n.ReadBy).HasColumnName("read_by");
        builder.HasIndex(n => new { n.UserId, n.ReadAt }).HasDatabaseName("ix_ntf_notification_user");
        builder.HasIndex(n => new { n.Role, n.ReadAt }).HasDatabaseName("ix_ntf_notification_role");
        builder.Ignore(n => n.DomainEvents);
    }
}
