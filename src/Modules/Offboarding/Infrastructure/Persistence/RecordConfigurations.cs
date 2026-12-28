using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Offboarding.Infrastructure.Persistence;

internal sealed class HandoverItemConfiguration : IEntityTypeConfiguration<HandoverItem>
{
    public void Configure(EntityTypeBuilder<HandoverItem> builder)
    {
        builder.Ignore(i => i.Events);
        builder.MapLeaverRecord("ofb_handover_item");
        builder.Property(i => i.Title).HasMaxLength(HandoverItem.MaxTitleLength);
        builder.Property(i => i.Details).HasMaxLength(HandoverItem.MaxDetailsLength);
        builder.Property(i => i.Link).HasMaxLength(HandoverItem.MaxLinkLength);
        builder.Property(i => i.Question).HasMaxLength(HandoverItem.MaxResponseLength);
        builder.Property(i => i.ReturnReason).HasMaxLength(HandoverItem.MaxResponseLength);
        builder.HasIndex(i => i.ReceiverId).HasDatabaseName("ix_ofb_handover_item_receiver");
        builder.HasChildren<HandoverItem, HandoverEvent>("_events", "ItemId");
    }
}

internal sealed class HandoverEventConfiguration : IEntityTypeConfiguration<HandoverEvent>
{
    public void Configure(EntityTypeBuilder<HandoverEvent> builder)
    {
        builder.MapTable("ofb_handover_event");
        builder.Property<long>("ItemId").HasColumnName("item_id");
        builder.Property(e => e.Action).HasMaxLength(20);
        builder.Property(e => e.Note).HasMaxLength(HandoverItem.MaxResponseLength);
    }
}

internal sealed class HandoverSessionConfiguration : IEntityTypeConfiguration<HandoverSession>
{
    public void Configure(EntityTypeBuilder<HandoverSession> builder)
    {
        builder.MapLeaverRecord("ofb_handover_session");
        builder.ToTable(t => t.HasCheckConstraint("ck_ofb_handover_session_range", "end_at > start_at"));
        builder.Property(s => s.Place).HasMaxLength(200);
        builder.Property(s => s.Topic).HasMaxLength(500);
        builder.HasIndex(s => s.ReceiverId).HasDatabaseName("ix_ofb_handover_session_receiver");
    }
}

internal sealed class ReturnItemConfiguration : IEntityTypeConfiguration<ReturnItem>
{
    public void Configure(EntityTypeBuilder<ReturnItem> builder)
    {
        builder.MapLeaverRecord("ofb_return_item");
        builder.ToTable(t => t.HasCheckConstraint("ck_ofb_return_item_received",
            "(status = 'Received') = (condition IS NOT NULL AND received_at IS NOT NULL)"));
        builder.Property(i => i.AssetKind).HasMaxLength(30);
        builder.Property(i => i.AssetCode).HasMaxLength(50);
        builder.Property(i => i.Note).HasMaxLength(ReturnItem.MaxNoteLength);
    }
}

internal sealed class AccessRevocationConfiguration : IEntityTypeConfiguration<AccessRevocation>
{
    public void Configure(EntityTypeBuilder<AccessRevocation> builder)
    {
        builder.MapLeaverRecord("ofb_access_revocation");
        builder.Property(a => a.System).HasMaxLength(100);
        builder.Property(a => a.Account).HasMaxLength(254);
        builder.Property(a => a.LedgerCode).HasMaxLength(50);
        builder.Property(a => a.Note).HasMaxLength(1000);
        builder.Property(a => a.ForwardTo).HasMaxLength(254);
    }
}

internal sealed class ClearanceConfiguration : IEntityTypeConfiguration<Clearance>
{
    public void Configure(EntityTypeBuilder<Clearance> builder)
    {
        builder.MapLeaverRecord("ofb_clearance");
        builder.ToTable(t => t.HasCheckConstraint("ck_ofb_clearance_outstanding",
            "status <> 'Outstanding' OR (amount > 0 AND basis IS NOT NULL)"));
        builder.Property(c => c.Basis).HasMaxLength(Clearance.MaxBasisLength);
        builder.HasIndex(c => new { c.LeaverId, c.DepartmentId }).IsUnique().HasDatabaseName("ux_ofb_clearance_leaver_department");
        builder.HasOne<StoredFileRecord>().WithMany().HasForeignKey(c => c.EvidenceFileId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class SettlementInputConfiguration : IEntityTypeConfiguration<SettlementInput>
{
    public void Configure(EntityTypeBuilder<SettlementInput> builder)
    {
        builder.Ignore(s => s.Lines);
        builder.MapTable("ofb_settlement_input");
        builder.HasOne(s => s.Leaver).WithMany().HasForeignKey(s => s.LeaverId).OnDelete(DeleteBehavior.Restrict).IsRequired();
        builder.HasIndex(s => s.LeaverId).IsUnique().HasDatabaseName("ux_ofb_settlement_input_leaver");
        builder.Property(s => s.ExportFileKey).HasMaxLength(300);
        builder.HasChildren<SettlementInput, SettlementLine>("_lines", "SettlementId");
    }
}

internal sealed class SettlementLineConfiguration : IEntityTypeConfiguration<SettlementLine>
{
    public void Configure(EntityTypeBuilder<SettlementLine> builder)
    {
        builder.MapTable("ofb_settlement_line");
        builder.Property<long>("SettlementId").HasColumnName("settlement_id");
        builder.Property(l => l.Value).HasPrecision(18, 2);
        builder.Property(l => l.Unit).HasMaxLength(20);
        builder.Property(l => l.Source).HasMaxLength(1200);
    }
}

internal sealed class OffboardingDocumentConfiguration : IEntityTypeConfiguration<OffboardingDocument>
{
    public void Configure(EntityTypeBuilder<OffboardingDocument> builder)
    {
        builder.MapLeaverRecord("ofb_document");
        builder.Property(d => d.Body).HasMaxLength(OffboardingDocument.MaxBodyLength);
        builder.HasIndex(d => new { d.LeaverId, d.DocType }).IsUnique().HasFilter("status = 'Draft'").HasDatabaseName("ux_ofb_document_draft");
        builder.HasOne(d => d.SignedFile).WithMany().HasForeignKey(d => d.SignedFileId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class StoredFileRecordConfiguration : IEntityTypeConfiguration<StoredFileRecord>
{
    public void Configure(EntityTypeBuilder<StoredFileRecord> builder)
    {
        builder.MapTable("ofb_file");
        builder.Property(f => f.Name).HasMaxLength(255);
        builder.Property(f => f.ContentType).HasMaxLength(100);
        builder.Property(f => f.FileKey).HasMaxLength(300);
    }
}

internal sealed class ExitInterviewConfiguration : IEntityTypeConfiguration<ExitInterview>
{
    public void Configure(EntityTypeBuilder<ExitInterview> builder)
    {
        builder.MapTable("ofb_exit_interview");
        builder.HasOne(e => e.Leaver).WithMany().HasForeignKey(e => e.LeaverId).OnDelete(DeleteBehavior.Restrict).IsRequired();
        builder.HasIndex(e => e.LeaverId).IsUnique().HasDatabaseName("ux_ofb_exit_interview_leaver");
        builder.HasIndex(e => e.RecordedAt).HasDatabaseName("ix_ofb_exit_interview_recorded");
        builder.Property(e => e.GroupName).HasMaxLength(150);
    }
}

internal sealed class CaseMessageConfiguration : IEntityTypeConfiguration<CaseMessage>
{
    public void Configure(EntityTypeBuilder<CaseMessage> builder)
    {
        builder.MapTable("ofb_message");
        builder.Property(m => m.Text).HasMaxLength(CaseMessage.MaxLength);
        builder.Property(m => m.TaskCode).HasMaxLength(40);
        builder.Property(m => m.AuthorName).HasMaxLength(150);
        builder.Property(m => m.AuthorRole).HasMaxLength(30);
        builder.HasOne<OffboardingProcess>().WithMany().HasForeignKey(m => m.ProcessId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(m => new { m.ProcessId, m.Channel, m.Id }).HasDatabaseName("ix_ofb_message_process");
    }
}

internal sealed class TaskProgressEntryConfiguration : IEntityTypeConfiguration<TaskProgressEntry>
{
    public void Configure(EntityTypeBuilder<TaskProgressEntry> builder)
    {
        builder.MapTable("ofb_task_progress");
        builder.ToTable(t => t.HasCheckConstraint("ck_ofb_task_progress_percent", "percent BETWEEN 0 AND 100"));
        builder.Property(p => p.TaskCode).HasMaxLength(40);
        builder.Property(p => p.Result).HasMaxLength(1000);
        builder.Property(p => p.Note).HasMaxLength(1000);
        builder.HasOne<OffboardingProcess>().WithMany().HasForeignKey(p => p.ProcessId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(p => new { p.ProcessId, p.TaskCode, p.Id }).HasDatabaseName("ix_ofb_task_progress_task");
    }
}

internal sealed class LibraryItemConfiguration : IEntityTypeConfiguration<LibraryItem>
{
    public void Configure(EntityTypeBuilder<LibraryItem> builder)
    {
        builder.MapTable("ofb_library_item");
        builder.Property(i => i.DocType).HasMaxLength(40);
        builder.Property(i => i.Name).HasMaxLength(LibraryItem.MaxNameLength);
        builder.Property(i => i.FileKey).HasMaxLength(300);
        builder.HasOne<OffboardingProcess>().WithMany().HasForeignKey(i => i.ProcessId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(i => new { i.ProcessId, i.Kind }).HasDatabaseName("ix_ofb_library_item_process");
    }
}

internal sealed class ReminderEntryConfiguration : IEntityTypeConfiguration<ReminderEntry>
{
    public void Configure(EntityTypeBuilder<ReminderEntry> builder)
    {
        builder.MapTable("ofb_reminder_log");
        builder.Property(r => r.ItemType).HasMaxLength(30);
        builder.Property(r => r.Milestone).HasMaxLength(30);
        builder.HasIndex(r => new { r.ItemType, r.ItemId, r.DueAt, r.Milestone }).IsUnique().HasDatabaseName("ux_ofb_reminder_log");
    }
}
