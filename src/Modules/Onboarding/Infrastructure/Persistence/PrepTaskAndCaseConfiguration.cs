using HRM.Onboarding.Domain;
using HRM.Platform.Persistence;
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

        builder.HasMany<PrepTaskNote>("_notes").WithOne().HasForeignKey("PrepTaskId").OnDelete(DeleteBehavior.Restrict).IsRequired();
        builder.Navigation("_notes").UsePropertyAccessMode(PropertyAccessMode.Field);
        builder.Ignore(t => t.Notes);
        builder.Ignore(t => t.IsDone);
        builder.Ignore(t => t.DomainEvents);
    }
}

/// <summary>Table <c>onb_case</c>: one open case per new hire (BR-ONB-01).</summary>
internal sealed class OnboardingCaseConfiguration : IEntityTypeConfiguration<OnboardingCase>
{
    public const string PortalUserSequence = "onb_portal_user_seq";

    public void Configure(EntityTypeBuilder<OnboardingCase> builder)
    {
        builder.ToTable("onb_case", t =>
        {
            t.HasCheckConstraint("ck_onb_case_status", "status IN ('Preparing','ReadyDay1','Integrating','Closed','Cancelled')");
            t.HasCheckConstraint("ck_onb_case_closed", "(closed_at IS NOT NULL) = (status IN ('Closed','Cancelled'))");
        });

        builder.HasKey(c => c.Id);
        builder.Property(c => c.Id).HasColumnName("id").UseIdentityByDefaultColumn();
        builder.Property(c => c.ProcessId).HasColumnName("process_id").IsRequired();
        builder.Property(c => c.ProcessPersonId).HasColumnName("process_person_id").IsRequired();
        builder.Property(c => c.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(16).IsRequired();
        builder.Property(c => c.PortalUserId).HasColumnName("portal_user_id");
        builder.Property(c => c.ReadyDay1At).HasColumnName("ready_day1_at");
        builder.Property(c => c.ProbationEndDate).HasColumnName("probation_end_date");
        builder.Property(c => c.ProbationReviewDate).HasColumnName("probation_review_date");
        builder.Property(c => c.CancelRequestedAt).HasColumnName("cancel_requested_at");
        builder.Property(c => c.ClosedAt).HasColumnName("closed_at");
        builder.HasIndex(c => c.PortalUserId).IsUnique().HasDatabaseName("ux_onb_case_portal_user");
        if (builder.Metadata.Model.FindSequence(PortalUserSequence, HrmDbContext.Schema) is null)
        {
            // Far above real user IDs, so a temporary portal ID never meets an employee ID.
            builder.Metadata.Model.AddSequence(PortalUserSequence, HrmDbContext.Schema).StartValue = 1_000_000;
        }

        builder.Property(c => c.OpenedAt).HasColumnName("opened_at").IsRequired();

        builder.HasIndex(c => c.ProcessPersonId)
            .IsUnique()
            .HasFilter("status NOT IN ('Closed','Cancelled')")
            .HasDatabaseName("ux_onb_case_person_open");

        builder.Ignore(c => c.IsOpen);
        builder.Ignore(c => c.IsActive);
        builder.Ignore(c => c.DomainEvents);
    }
}
