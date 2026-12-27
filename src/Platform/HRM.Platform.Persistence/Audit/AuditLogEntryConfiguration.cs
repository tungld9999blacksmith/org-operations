using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Platform.Persistence.Audit;

internal sealed class AuditLogEntryConfiguration : IEntityTypeConfiguration<AuditLogEntry>
{
    public void Configure(EntityTypeBuilder<AuditLogEntry> builder)
    {
        builder.ToTable("shared_audit_log");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").UseIdentityByDefaultColumn();
        builder.Property(x => x.At).HasColumnName("at").IsRequired();
        builder.Property(x => x.ActorId).HasColumnName("actor_id").IsRequired();
        builder.Property(x => x.Action).HasColumnName("action").HasMaxLength(60).IsRequired();
        builder.Property(x => x.EntityType).HasColumnName("entity_type").HasMaxLength(40).IsRequired();
        builder.Property(x => x.EntityId).HasColumnName("entity_id");
        builder.Property(x => x.Detail).HasColumnName("detail").HasMaxLength(AuditLogEntry.MaxDetailLength);
        builder.Property(x => x.OnBehalf).HasColumnName("on_behalf").IsRequired();
        builder.Property(x => x.TraceId).HasColumnName("trace_id").HasMaxLength(64);
        builder.HasIndex(x => new { x.EntityType, x.EntityId, x.At }).HasDatabaseName("ix_shared_audit_log_entity");
    }
}
