using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Onboarding.Infrastructure.Persistence;

internal sealed class StepOutcomeConfiguration : IEntityTypeConfiguration<StepOutcome>
{
    public void Configure(EntityTypeBuilder<StepOutcome> builder)
    {
        builder.Ignore(o => o.Acknowledgements);
        builder.Ignore(o => o.IsDone);
        builder.Property<long>("StepId");
        builder.MapRecord("onb_outcome");
        builder.ToTable(t => t.HasCheckConstraint("ck_onb_outcome_assignee_type", "assignee_type IN ('Dept','User','NewHire')"));
        // Template outcomes can be longer than the outcomes HR types (onb_template_outcome.text).
        builder.Property(o => o.Text).HasMaxLength(500).IsRequired();
        builder.Property(o => o.CompletedRole).HasMaxLength(30);
        builder.Property(o => o.ResultText).HasMaxLength(500);
        builder.HasChildren<StepOutcome, OutcomeAcknowledgement>("_acknowledgements", "OutcomeId");
        builder.HasIndex("StepId").HasDatabaseName("ix_onb_outcome_step");
    }
}

internal sealed class OutcomeAcknowledgementConfiguration : IEntityTypeConfiguration<OutcomeAcknowledgement>
{
    public void Configure(EntityTypeBuilder<OutcomeAcknowledgement> builder)
    {
        builder.Property<long>("OutcomeId");
        builder.MapRecord("onb_outcome_ack");
        builder.HasOne<ProcessPerson>().WithMany().HasForeignKey(a => a.ProcessPersonId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex("OutcomeId", nameof(OutcomeAcknowledgement.ProcessPersonId)).IsUnique().HasDatabaseName("ux_onb_outcome_ack_person");
    }
}

internal sealed class PrepTaskNoteConfiguration : IEntityTypeConfiguration<PrepTaskNote>
{
    public void Configure(EntityTypeBuilder<PrepTaskNote> builder)
    {
        builder.Property<long>("PrepTaskId");
        builder.MapRecord("onb_prep_note");
        builder.Property(n => n.Text).HasMaxLength(PrepTaskNote.MaxLength).IsRequired();
    }
}
