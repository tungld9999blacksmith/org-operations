using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Platform.Persistence.Outbox;

/// <summary>Maps the outbox table (Fluent API, ADR-028). Table and column names are written by hand in snake_case to match the dispatcher's SQL.</summary>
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
        // Index for the claim query: PENDING rows that are due.
        builder.HasIndex(x => new { x.Status, x.NextAttemptAt }).HasDatabaseName("ix_shared_outbox_message_status_next");
    }
}
