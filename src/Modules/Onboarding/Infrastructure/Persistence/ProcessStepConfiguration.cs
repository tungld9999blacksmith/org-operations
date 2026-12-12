using HRM.Onboarding.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Onboarding.Infrastructure.Persistence;

/// <summary>Tables <c>onb_step</c> and <c>onb_step_variant</c>.</summary>
internal sealed class ProcessStepConfiguration : IEntityTypeConfiguration<ProcessStep>
{
    public void Configure(EntityTypeBuilder<ProcessStep> builder)
    {
        builder.ToTable("onb_step", t =>
        {
            t.HasCheckConstraint("ck_onb_step_phase", "phase IN ('Before','Day1','Week1')");
        });

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id").UseIdentityByDefaultColumn();
        builder.Property(s => s.ProcessId).HasColumnName("process_id").IsRequired();

        builder.Property(s => s.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
        builder.Property(s => s.Phase).HasColumnName("phase").HasConversion<string>().HasMaxLength(16).IsRequired();
        builder.Property(s => s.DayOffset).HasColumnName("day_offset").IsRequired();
        builder.Property(s => s.StartTime).HasColumnName("start_time");
        builder.Property(s => s.EndTime).HasColumnName("end_time");
        builder.Property(s => s.IsDeadlineOnly).HasColumnName("is_deadline_only").IsRequired();
        builder.Property(s => s.Location).HasColumnName("location").HasMaxLength(200);
        builder.Property(s => s.NewHireAction).HasColumnName("new_hire_action").HasMaxLength(1000);
        builder.Property(s => s.SortOrder).HasColumnName("sort_order").IsRequired();
        builder.Property(s => s.DueAt).HasColumnName("due_at").IsRequired();
        builder.Property(s => s.HasVariants).HasColumnName("has_variants").IsRequired();
        builder.Property(s => s.DeletedAt).HasColumnName("deleted_at");

        builder.HasIndex(s => new { s.ProcessId, s.SortOrder }).HasDatabaseName("ix_onb_step_process_sort");

        builder.HasMany<StepVariant>("_variants").WithOne().HasForeignKey("StepId").OnDelete(DeleteBehavior.Restrict);
        builder.Navigation("_variants").UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Ignore(s => s.Variants);
        builder.Ignore(s => s.IsActive);
        builder.Ignore(s => s.DomainEvents);
    }
}

internal sealed class StepVariantConfiguration : IEntityTypeConfiguration<StepVariant>
{
    public void Configure(EntityTypeBuilder<StepVariant> builder)
    {
        builder.ToTable("onb_step_variant", t =>
        {
            t.HasCheckConstraint("ck_onb_step_variant_kind", "variant_kind IN ('Device','Logistics','Documents','Department')");
        });

        builder.HasKey(v => v.Id);
        builder.Property(v => v.Id).HasColumnName("id").UseIdentityByDefaultColumn();
        builder.Property<long>("StepId").HasColumnName("step_id").IsRequired();
        builder.Property(v => v.ProcessPersonId).HasColumnName("process_person_id").IsRequired();
        builder.Property(v => v.Kind).HasColumnName("variant_kind").HasConversion<string>().HasMaxLength(16).IsRequired();
        builder.Property(v => v.Value).HasColumnName("value").HasMaxLength(500).IsRequired();

        builder.HasIndex("StepId", nameof(StepVariant.Kind), nameof(StepVariant.ProcessPersonId))
            .IsUnique()
            .HasDatabaseName("ux_onb_step_variant_person_kind");

        builder.HasOne<ProcessPerson>().WithMany().HasForeignKey(v => v.ProcessPersonId).OnDelete(DeleteBehavior.Restrict);
        builder.Ignore(v => v.DomainEvents);
    }
}
