using HRM.Organization.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Organization.Infrastructure.Persistence;

/// <summary>Ids are not generated: they are the ids of the source HR system.</summary>
internal sealed class DepartmentConfiguration : IEntityTypeConfiguration<Department>
{
    public void Configure(EntityTypeBuilder<Department> builder)
    {
        builder.ToTable("org_department");
        builder.HasKey(d => d.Id);
        builder.Property(d => d.Id).HasColumnName("id").ValueGeneratedNever();
        builder.Property(d => d.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
        builder.Property(d => d.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
        builder.HasIndex(d => d.Code).IsUnique().HasDatabaseName("ux_org_department_code");
        builder.Ignore(d => d.DomainEvents);
    }
}

internal sealed class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
{
    public void Configure(EntityTypeBuilder<Employee> builder)
    {
        builder.ToTable("org_employee");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("user_id").ValueGeneratedNever();
        builder.Property(e => e.FullName).HasColumnName("full_name").HasMaxLength(150).IsRequired();
        builder.Property(e => e.Email).HasColumnName("email").HasMaxLength(254);
        builder.Property(e => e.JobTitle).HasColumnName("job_title").HasMaxLength(150);
        builder.Property(e => e.DepartmentId).HasColumnName("department_id");
        builder.Property(e => e.IsLead).HasColumnName("is_lead").IsRequired();
        builder.Property(e => e.IsActive).HasColumnName("is_active").IsRequired();
        builder.HasOne<Department>().WithMany().HasForeignKey(e => e.DepartmentId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(e => new { e.DepartmentId, e.IsLead }).HasDatabaseName("ix_org_employee_department");
        builder.Ignore(e => e.DomainEvents);
    }
}

internal sealed class EmploymentRecordConfiguration : IEntityTypeConfiguration<EmploymentRecord>
{
    public void Configure(EntityTypeBuilder<EmploymentRecord> builder)
    {
        builder.ToTable("org_employment");
        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("employee_id").ValueGeneratedNever();
        builder.Property(e => e.ContractType).HasColumnName("contract_type").HasConversion<string>().HasMaxLength(20).IsRequired();
        builder.Property(e => e.ManagerId).HasColumnName("manager_id");
        builder.Property(e => e.UnusedLeaveDays).HasColumnName("unused_leave_days").HasPrecision(6, 2).IsRequired();
        builder.Property(e => e.TrainingCommitments).HasColumnName("training_commitments").IsRequired();
        builder.Property(e => e.WorkedDays).HasColumnName("worked_days").HasPrecision(6, 2).IsRequired();
        builder.Property(e => e.TimesheetThrough).HasColumnName("timesheet_through");
        builder.HasOne<Employee>().WithOne().HasForeignKey<EmploymentRecord>(e => e.Id).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne<Employee>().WithMany().HasForeignKey(e => e.ManagerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasIndex(e => e.ManagerId).HasDatabaseName("ix_org_employment_manager");
        builder.Ignore(e => e.DomainEvents);
    }
}

internal sealed class BusySlotConfiguration : IEntityTypeConfiguration<BusySlot>
{
    public void Configure(EntityTypeBuilder<BusySlot> builder)
    {
        builder.ToTable("org_busy_slot", t => t.HasCheckConstraint("ck_org_busy_slot_range", "ends_at > starts_at"));
        builder.HasKey(b => b.Id);
        builder.Property(b => b.Id).HasColumnName("id").UseIdentityByDefaultColumn();
        builder.Property(b => b.EmployeeId).HasColumnName("employee_id").IsRequired();
        builder.Property(b => b.StartsAt).HasColumnName("starts_at").IsRequired();
        builder.Property(b => b.EndsAt).HasColumnName("ends_at").IsRequired();
        builder.HasOne<Employee>().WithMany().HasForeignKey(b => b.EmployeeId).OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(b => new { b.EmployeeId, b.StartsAt }).HasDatabaseName("ix_org_busy_slot_employee");
        builder.Ignore(b => b.DomainEvents);
    }
}
