using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Onboarding.Infrastructure.Persistence;

internal sealed class LibraryItemConfiguration : IEntityTypeConfiguration<LibraryItem>
{
    public void Configure(EntityTypeBuilder<LibraryItem> builder)
    {
        builder.MapRecord("onb_library_item");
        builder.ToTable(t => t.HasCheckConstraint("ck_onb_library_item_content", "(file_key IS NULL) <> (content IS NULL)"));
        builder.Property(i => i.DocType).HasMaxLength(30).IsRequired();
        builder.Property(i => i.Name).HasMaxLength(LibraryItem.MaxNameLength).IsRequired();
        builder.Property(i => i.Source).HasMaxLength(500);
        builder.Property(i => i.ContentType).HasMaxLength(100).IsRequired();
        builder.Property(i => i.FileKey).HasMaxLength(300);
        builder.HasOne<OnboardingProcess>().WithMany().HasForeignKey(i => i.ProcessId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(i => new { i.ProcessId, i.Kind }).HasDatabaseName("ix_onb_library_item_process");
    }
}

internal sealed class AiSuggestionConfiguration : IEntityTypeConfiguration<AiSuggestion>
{
    public void Configure(EntityTypeBuilder<AiSuggestion> builder)
    {
        builder.MapRecord("onb_ai_suggestion");
        builder.ToTable(t => t.HasCheckConstraint("ck_onb_ai_suggestion_status", "status IN ('Pending','Applied','Dismissed')"));
        builder.Property(s => s.Feature).HasMaxLength(40).IsRequired();
        builder.Property(s => s.TargetRef).HasMaxLength(60).IsRequired();
        builder.Property(s => s.Output).IsRequired();
        builder.Property(s => s.Model).HasMaxLength(100);
        builder.Property(s => s.PromptVersion).HasMaxLength(20).IsRequired();
        builder.HasOne<OnboardingProcess>().WithMany().HasForeignKey(s => s.ProcessId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class ReminderLogEntryConfiguration : IEntityTypeConfiguration<ReminderLogEntry>
{
    public void Configure(EntityTypeBuilder<ReminderLogEntry> builder)
    {
        builder.MapRecord("shared_reminder_log");
        builder.Property(r => r.ItemType).HasMaxLength(20).IsRequired();
        builder.Property(r => r.Milestone).HasMaxLength(20).IsRequired();
        builder.HasIndex(r => new { r.ItemType, r.ItemId, r.DueAt, r.Milestone }).IsUnique().HasDatabaseName("ux_shared_reminder_log_item_milestone");
    }
}
