using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Offboarding.Infrastructure.Persistence;

internal sealed class OffboardingProcessConfiguration : IEntityTypeConfiguration<OffboardingProcess>
{
    public void Configure(EntityTypeBuilder<OffboardingProcess> builder)
    {
        builder.Ignore(p => p.Leavers);
        builder.Ignore(p => p.Steps);
        builder.Ignore(p => p.PrepTasks);
        builder.Ignore(p => p.CurrentLeavers);
        builder.Ignore(p => p.ActiveSteps);
        builder.MapTable("ofb_process");
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("ck_ofb_process_status",
                "status IN ('Draft','Running','AwaitingSettlement','Closed','ClosedWithOutstanding','Cancelled')");
            t.HasCheckConstraint("ck_ofb_process_outstanding", "status <> 'ClosedWithOutstanding' OR outstanding_owner_id IS NOT NULL");
        });
        builder.Property(p => p.Code).HasMaxLength(20);
        builder.Property(p => p.Name).HasMaxLength(OffboardingProcess.MaxNameLength);
        builder.Property(p => p.Notes).HasMaxLength(OffboardingProcess.MaxNotesLength);
        builder.Property(p => p.CloseNote).HasMaxLength(2000);
        builder.HasIndex(p => p.Code).IsUnique().HasDatabaseName("ux_ofb_process_code");
        builder.HasIndex(p => new { p.Status, p.LastWorkingDay }).HasDatabaseName("ix_ofb_process_status_lwd");
        builder.HasOne<OffboardingTemplate>().WithMany().HasForeignKey(p => p.TemplateId).OnDelete(DeleteBehavior.Restrict);
        builder.HasChildren<OffboardingProcess, Leaver>("_leavers", nameof(Leaver.ProcessId));
        builder.HasChildren<OffboardingProcess, OffboardingStep>("_steps", nameof(OffboardingStep.ProcessId));
        builder.HasChildren<OffboardingProcess, OffboardingPrepTask>("_prepTasks", nameof(OffboardingPrepTask.ProcessId));
    }
}

internal sealed class LeaverConfiguration : IEntityTypeConfiguration<Leaver>
{
    public void Configure(EntityTypeBuilder<Leaver> builder)
    {
        builder.MapTable("ofb_leaver");
        builder.Property(l => l.FullName).HasMaxLength(150);
        builder.Property(l => l.Email).HasMaxLength(254);
        builder.Property(l => l.JobTitle).HasMaxLength(150);
        builder.Property(l => l.DepartmentName).HasMaxLength(150);

        // One open case for each employee (AC-UC-OFB-02).
        builder.HasIndex(l => l.EmployeeId).IsUnique().HasFilter("status = 'Active'").HasDatabaseName("ux_ofb_leaver_employee_open");
        builder.HasIndex(l => l.ResignationId).HasDatabaseName("ix_ofb_leaver_resignation");
        builder.HasOne<ResignationRequest>().WithMany().HasForeignKey(l => l.ResignationId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<StoredFileRecord>().WithMany().HasForeignKey(l => l.AgreementFileId).OnDelete(DeleteBehavior.Restrict);
    }
}

internal sealed class OffboardingStepConfiguration : IEntityTypeConfiguration<OffboardingStep>
{
    public void Configure(EntityTypeBuilder<OffboardingStep> builder)
    {
        builder.Ignore(s => s.Outcomes);
        builder.MapTable("ofb_step");
        builder.ToTable(t =>
        {
            t.HasCheckConstraint("ck_ofb_step_owner", "owner_user_id IS NULL OR owner_department_id IS NULL");
            t.HasCheckConstraint("ck_ofb_step_phase", "phase IN ('BeforeLwd','Lwd','AfterLwd')");
        });
        builder.Property(s => s.Title).HasMaxLength(OffboardingStep.MaxTitleLength);
        builder.Property(s => s.Location).HasMaxLength(200);
        builder.Property(s => s.LeaverAction).HasMaxLength(500);
        builder.Property(s => s.DeclineReason).HasMaxLength(2000);
        builder.HasIndex(s => new { s.CompletedAt, s.DueAt }).HasDatabaseName("ix_ofb_step_due");
        builder.HasChildren<OffboardingStep, OffboardingOutcome>("_outcomes", "StepId");
    }
}

internal sealed class OffboardingOutcomeConfiguration : IEntityTypeConfiguration<OffboardingOutcome>
{
    public void Configure(EntityTypeBuilder<OffboardingOutcome> builder)
    {
        builder.MapTable("ofb_outcome");
        builder.Property<long>("StepId").HasColumnName("step_id");
        builder.Property(o => o.Text).HasMaxLength(OffboardingOutcome.MaxTextLength);
        builder.Property(o => o.ResultText).HasMaxLength(OffboardingOutcome.MaxResultLength);
        builder.Property(o => o.CompletedRole).HasMaxLength(30);
    }
}

internal sealed class OffboardingPrepTaskConfiguration : IEntityTypeConfiguration<OffboardingPrepTask>
{
    public void Configure(EntityTypeBuilder<OffboardingPrepTask> builder)
    {
        builder.MapTable("ofb_prep_task");
        builder.Property(t => t.Text).HasMaxLength(OffboardingPrepTask.MaxTextLength);
        builder.Property(t => t.Note).HasMaxLength(OffboardingPrepTask.MaxNoteLength);
        builder.Property(t => t.NotApplicableReason).HasMaxLength(500);
        builder.HasOne<OffboardingStep>().WithMany().HasForeignKey(t => t.StepId).OnDelete(DeleteBehavior.SetNull);
    }
}

internal sealed class ResignationRequestConfiguration : IEntityTypeConfiguration<ResignationRequest>
{
    public void Configure(EntityTypeBuilder<ResignationRequest> builder)
    {
        builder.Ignore(r => r.Approvals);
        builder.Ignore(r => r.CurrentStep);
        builder.MapTable("ofb_resignation");
        builder.ToTable(t => t.HasCheckConstraint("ck_ofb_resignation_approved", "status <> 'Approved' OR approved_lwd IS NOT NULL"));
        builder.Property(r => r.Note).HasMaxLength(ResignationRequest.MaxNoteLength);
        builder.Property(r => r.WithdrawReason).HasMaxLength(ResignationRequest.MaxNoteLength);

        // Two requests sent at the same moment cannot both be open.
        builder.HasIndex(r => r.EmployeeId).IsUnique().HasFilter("status IN ('Submitted','InApproval')")
            .HasDatabaseName("ux_ofb_resignation_employee_pending");
        builder.HasOne<StoredFileRecord>().WithMany().HasForeignKey(r => r.AgreementFileId).OnDelete(DeleteBehavior.Restrict);
        builder.HasChildren<ResignationRequest, ResignationApproval>("_approvals", "ResignationId");
    }
}

internal sealed class ResignationApprovalConfiguration : IEntityTypeConfiguration<ResignationApproval>
{
    public void Configure(EntityTypeBuilder<ResignationApproval> builder)
    {
        builder.MapTable("ofb_resignation_approval");
        builder.Property<long>("ResignationId").HasColumnName("resignation_id");
        builder.Property(a => a.Note).HasMaxLength(ResignationRequest.MaxNoteLength);
        builder.HasIndex("ResignationId", nameof(ResignationApproval.StepNo)).IsUnique().HasDatabaseName("ux_ofb_resignation_approval_step");
    }
}
