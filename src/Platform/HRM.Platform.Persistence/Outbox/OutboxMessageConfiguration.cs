using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Platform.Persistence.Outbox;

/// <summary>Ánh xạ bảng outbox (Fluent API, ADR-028). Tên bảng và cột viết tay theo snake_case để khớp SQL của dispatcher.</summary>
internal sealed class OutboxMessageConfiguration : IEntityTypeConfiguration<OutboxMessage>
{
    public void Configure(EntityTypeBuilder<OutboxMessage> builder)
    {
        builder.ToTable("shared_outbox_message");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Id).HasColumnName("id").ValueGeneratedOnAdd();
        builder.Property(x => x.EventId).HasColumnName("event_id").IsRequired();
        builder.Property(x => x.EventType).HasColumnName("event_type").HasMaxLength(200).IsRequired();
        builder.Property(x => x.SchemaVersion).HasColumnName("schema_version").IsRequired();
        builder.Property(x => x.Payload).HasColumnName("payload").HasColumnType("jsonb").IsRequired();
        builder.Property(x => x.DedupKey).HasColumnName("dedup_key").HasMaxLength(200);
        builder.Property(x => x.Status).HasColumnName("status").HasMaxLength(20).IsRequired();
        builder.Property(x => x.Attempts).HasColumnName("attempts").IsRequired();
        builder.Property(x => x.NextAttemptAt).HasColumnName("next_attempt_at").IsRequired();
        builder.Property(x => x.LeaseUntil).HasColumnName("lease_until");
        builder.Property(x => x.LastErrorType).HasColumnName("last_error_type").HasMaxLength(200);
        builder.Property(x => x.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(x => x.ProcessedAt).HasColumnName("processed_at");
        builder.Property(x => x.CorrelationId).HasColumnName("correlation_id").HasMaxLength(100);
        builder.Property(x => x.TraceId).HasColumnName("trace_id").HasMaxLength(64);

        builder.HasIndex(x => x.EventId).IsUnique();
        builder.HasIndex(x => x.DedupKey).IsUnique().HasFilter("dedup_key IS NOT NULL");
        // Chỉ mục cho truy vấn claim: PENDING đến hạn.
        builder.HasIndex(x => new { x.Status, x.NextAttemptAt }).HasDatabaseName("ix_shared_outbox_message_status_next");
    }
}
