using HRM.Platform.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.TicketManagement.Infrastructure.Persistence;

internal sealed class ExecutionTicketConfiguration : IEntityTypeConfiguration<ExecutionTicket>
{
    public const string CodeSequence = "tkt_ticket_code_seq";

    public void Configure(EntityTypeBuilder<ExecutionTicket> builder)
    {
        if (builder.Metadata.Model.FindSequence(CodeSequence, HrmDbContext.Schema) is null)
        {
            builder.Metadata.Model.AddSequence(CodeSequence, HrmDbContext.Schema);
        }

        builder.ToTable("tkt_ticket", t =>
        {
            t.HasCheckConstraint("ck_tkt_ticket_status", "status IN ('Sent','Pending','Accepted','DeptAssigned','Declined','Done')");
            t.HasCheckConstraint("ck_tkt_ticket_kind", "kind IN ('Task','Provision','Recovery')");
            t.HasCheckConstraint("ck_tkt_ticket_recipient", "assignee_id IS NOT NULL OR department_id IS NOT NULL");
            t.HasCheckConstraint("ck_tkt_ticket_closed", "(closed_at IS NOT NULL) = (status IN ('Declined','Done'))");
        });

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id").UseIdentityByDefaultColumn();
        builder.Property(t => t.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
        builder.Property(t => t.Title).HasColumnName("title").HasMaxLength(ExecutionTicket.MaxTitleLength).IsRequired();
        builder.Property(t => t.Description).HasColumnName("description").HasMaxLength(ExecutionTicket.MaxDescriptionLength).IsRequired();
        builder.Property(t => t.DescriptionSource).HasColumnName("description_source").HasConversion<string>().HasMaxLength(16).IsRequired();
        builder.Property(t => t.AiSuggestionId).HasColumnName("ai_suggestion_id");
        builder.Property(t => t.Kind).HasColumnName("kind").HasConversion<string>().HasMaxLength(16).IsRequired();
        builder.Property(t => t.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(16).IsRequired();
        builder.Property(t => t.SourceModule).HasColumnName("source_module").HasMaxLength(30).IsRequired();
        builder.Property(t => t.SourceRef).HasColumnName("source_ref").IsRequired();
        builder.Property(t => t.ProcessId).HasColumnName("process_id").IsRequired();
        builder.Property(t => t.ProcessName).HasColumnName("process_name").HasMaxLength(200).IsRequired();
        builder.Property(t => t.AssigneeId).HasColumnName("assignee_id");
        builder.Property(t => t.DepartmentId).HasColumnName("department_id");
        builder.Property(t => t.AcceptDueAt).HasColumnName("accept_due_at");
        builder.Property(t => t.DueAt).HasColumnName("due_at").IsRequired();
        builder.Property(t => t.When).HasColumnName("schedule_text").HasMaxLength(100);
        builder.Property(t => t.Place).HasColumnName("place").HasMaxLength(200);
        builder.Property(t => t.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(t => t.CreatedBy).HasColumnName("created_by").IsRequired();
        builder.Property(t => t.ClosedAt).HasColumnName("closed_at");
        builder.Property(t => t.ClosedBy).HasColumnName("closed_by");
        builder.Property(t => t.Version).HasColumnName("version").IsConcurrencyToken().IsRequired();

        builder.HasIndex(t => t.Code).IsUnique().HasDatabaseName("ux_tkt_ticket_code");
        // One open ticket per step. Recovery tickets are excluded: a removed person can have one for each asset.
        builder.HasIndex(t => new { t.SourceModule, t.SourceRef })
            .IsUnique()
            .HasFilter("status NOT IN ('Declined','Done') AND kind <> 'Recovery'")
            .HasDatabaseName("ux_tkt_ticket_source_open");
        builder.HasIndex(t => new { t.AssigneeId, t.Status, t.DueAt }).HasDatabaseName("ix_tkt_ticket_assignee");
        builder.HasIndex(t => new { t.DepartmentId, t.Status, t.DueAt }).HasDatabaseName("ix_tkt_ticket_department");
        builder.HasIndex(t => t.ProcessId).HasDatabaseName("ix_tkt_ticket_process");

        builder.HasMany<TicketPerson>("_people").WithOne().HasForeignKey("TicketId").OnDelete(DeleteBehavior.Cascade).IsRequired();
        builder.HasMany<TicketHistoryEntry>("_history").WithOne().HasForeignKey("TicketId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        builder.Navigation("_people").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Navigation("_history").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Ignore(t => t.People);
        builder.Ignore(t => t.History);
        builder.Ignore(t => t.IsClosed);
        builder.Ignore(t => t.DomainEvents);
    }
}

internal sealed class TicketPersonConfiguration : IEntityTypeConfiguration<TicketPerson>
{
    public void Configure(EntityTypeBuilder<TicketPerson> builder)
    {
        builder.ToTable("tkt_ticket_person");
        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id").UseIdentityByDefaultColumn();
        builder.Property<long>("TicketId").HasColumnName("ticket_id");
        builder.Property(p => p.PersonId).HasColumnName("person_id").IsRequired();
        builder.Property(p => p.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        builder.Property(p => p.JobTitle).HasColumnName("job_title").HasMaxLength(150);
        builder.Property(p => p.Value).HasColumnName("value").HasMaxLength(2000);
        builder.Property(p => p.AssetCode).HasColumnName("asset_code").HasMaxLength(50);
        builder.HasIndex("TicketId", nameof(TicketPerson.PersonId)).IsUnique().HasDatabaseName("ux_tkt_ticket_person");
        builder.Ignore(p => p.DomainEvents);
    }
}

internal sealed class TicketHistoryEntryConfiguration : IEntityTypeConfiguration<TicketHistoryEntry>
{
    public void Configure(EntityTypeBuilder<TicketHistoryEntry> builder)
    {
        builder.ToTable("tkt_ticket_history");
        builder.HasKey(h => h.Id);
        builder.Property(h => h.Id).HasColumnName("id").UseIdentityByDefaultColumn();
        builder.Property<long>("TicketId").HasColumnName("ticket_id");
        builder.Property(h => h.Action).HasColumnName("action").HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(h => h.ActorId).HasColumnName("actor_id").IsRequired();
        builder.Property(h => h.Note).HasColumnName("note").HasMaxLength(2000);
        builder.Property(h => h.At).HasColumnName("at").IsRequired();
        builder.HasIndex("TicketId").HasDatabaseName("ix_tkt_ticket_history_ticket");
        builder.Ignore(h => h.DomainEvents);
    }
}
