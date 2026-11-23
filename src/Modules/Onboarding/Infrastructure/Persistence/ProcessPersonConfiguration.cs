using HRM.Onboarding.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Onboarding.Infrastructure.Persistence;

/// <summary>Bảng <c>onb_process_person</c>. Email lưu dạng chữ thường (xem <see cref="ProcessPerson.NormalizeEmail"/>).</summary>
internal sealed class ProcessPersonConfiguration : IEntityTypeConfiguration<ProcessPerson>
{
    public void Configure(EntityTypeBuilder<ProcessPerson> builder)
    {
        builder.ToTable("onb_process_person", t =>
        {
            t.HasCheckConstraint("ck_onb_process_person_status", "status IN ('Active','Removed')");
        });

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id").UseIdentityByDefaultColumn();
        builder.Property(p => p.ProcessId).HasColumnName("process_id").IsRequired();

        builder.Property(p => p.FullName).HasColumnName("full_name").HasMaxLength(150).IsRequired();
        builder.Property(p => p.Email).HasColumnName("email").HasMaxLength(254);
        builder.Property(p => p.JobTitle).HasColumnName("job_title").HasMaxLength(150);
        builder.Property(p => p.DepartmentId).HasColumnName("department_id");
        builder.Property(p => p.ManagerId).HasColumnName("manager_id");
        builder.Property(p => p.Source).HasColumnName("source").HasConversion<string>().HasMaxLength(16).IsRequired();
        builder.Property(p => p.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(16).IsRequired();
        builder.Property(p => p.RemovedReason).HasColumnName("removed_reason").HasMaxLength(1000);

        // Một người chỉ xuất hiện một lần trong cùng process khi còn hoạt động (ENT-ONB-001 mục 10).
        builder.HasIndex(p => new { p.ProcessId, p.Email })
            .IsUnique()
            .HasFilter("status = 'Active' AND email IS NOT NULL")
            .HasDatabaseName("ux_onb_process_person_email");

        builder.Ignore(p => p.IsActive);
        builder.Ignore(p => p.IsComplete);
        builder.Ignore(p => p.DomainEvents);
    }
}
