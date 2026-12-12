using HRM.Onboarding.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Onboarding.Infrastructure.Persistence;

/// <summary>Table <c>onb_prep_task</c> (preparation task).</summary>
internal sealed class PrepTaskConfiguration : IEntityTypeConfiguration<PrepTask>
{
    public void Configure(EntityTypeBuilder<PrepTask> builder)
    {
        builder.ToTable("onb_prep_task", t =>
        {
            t.HasCheckConstraint("ck_onb_prep_task_assignee", "assignee_type IN ('Hr','User','Dept','NewHire')");
        });

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id").UseIdentityByDefaultColumn();
        builder.Property(t => t.ProcessId).HasColumnName("process_id").IsRequired();

        builder.Property(t => t.Text).HasColumnName("text").HasMaxLength(300).IsRequired();
        builder.Property(t => t.AssigneeType).HasColumnName("assignee_type").HasConversion<string>().HasMaxLength(16).IsRequired();
        builder.Property(t => t.AssigneeRef).HasColumnName("assignee_ref").HasMaxLength(100);
        builder.Property(t => t.DayOffset).HasColumnName("day_offset");
        builder.Property(t => t.DueAt).HasColumnName("due_at");
        builder.Property(t => t.DoneAt).HasColumnName("done_at");
        builder.Property(t => t.DoneBy).HasColumnName("done_by");
        builder.Property(t => t.StepId).HasColumnName("step_id");
        builder.Property(t => t.NotApplicableReason).HasColumnName("na_reason").HasMaxLength(1000);

        // Query for overdue unfinished tasks (ENT-ONB-001 section 11).
        builder.HasIndex(t => t.DueAt)
            .HasFilter("done_at IS NULL")
            .HasDatabaseName("ix_onb_prep_task_due_open");

        builder.HasOne<ProcessStep>().WithMany().HasForeignKey(t => t.StepId).OnDelete(DeleteBehavior.Restrict);

        builder.Ignore(t => t.IsDone);
        builder.Ignore(t => t.DomainEvents);
    }
}

/// <summary>Table <c>onb_case</c>: one open case per new hire (BR-ONB-01).</summary>
internal sealed class OnboardingCaseConfiguration : IEntityTypeConfiguration<OnboardingCase>
{
    public void Configure(EntityTypeBuilder<OnboardingCase> builder)
    {
        builder.ToTable("onb_case", t =>
        {
            t.HasCheckConstraint("ck_onb_case_status", "status IN ('Preparing')");
        });

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id").UseIdentityByDefaultColumn();
        builder.Property(c => c.ProcessId).HasColumnName("process_id").IsRequired();
        builder.Property(c => c.ProcessPersonId).HasColumnName("process_person_id").IsRequired();
        builder.Property(c => c.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(16).IsRequired();
        builder.Property(c => c.OpenedAt).HasColumnName("opened_at").IsRequired();

        builder.HasIndex(c => c.ProcessPersonId)
            .IsUnique()
            .HasFilter("status NOT IN ('Closed','Cancelled')")
            .HasDatabaseName("ux_onb_case_person_open");

        builder.Ignore(c => c.DomainEvents);
    }
}
