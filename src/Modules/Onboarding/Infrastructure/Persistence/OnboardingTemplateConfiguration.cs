using HRM.Onboarding.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Onboarding.Infrastructure.Persistence;

/// <summary>Table <c>onb_template</c> (ENT-ONB-006): one row per template; the columns copy the latest version.</summary>
internal sealed class OnboardingTemplateConfiguration : IEntityTypeConfiguration<OnboardingTemplate>
{
    public void Configure(EntityTypeBuilder<OnboardingTemplate> builder)
    {
        builder.ToTable("onb_template", t =>
        {
            t.HasCheckConstraint("ck_onb_template_version_no", "version_no >= 1");
        });

        builder.HasKey(t => t.Id);
        builder.Property(t => t.Id).HasColumnName("id").UseIdentityByDefaultColumn();

        builder.Property(t => t.Name).HasColumnName("name").HasMaxLength(OnboardingTemplate.MaxNameLength).IsRequired();
        builder.Property(t => t.PositionGroup).HasColumnName("position_group").HasMaxLength(OnboardingTemplate.MaxScopeLength);
        builder.Property(t => t.DepartmentId).HasColumnName("department_id");
        builder.Property(t => t.Location).HasColumnName("location").HasMaxLength(OnboardingTemplate.MaxScopeLength);
        builder.Property(t => t.ContractType).HasColumnName("contract_type").HasMaxLength(OnboardingTemplate.MaxScopeLength);
        builder.Property(t => t.VersionNo).HasColumnName("version_no").IsRequired();
        builder.Property(t => t.EffectiveFrom).HasColumnName("effective_from").IsRequired();

        builder.Property(t => t.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(t => t.CreatedBy).HasColumnName("created_by").IsRequired();
        builder.Property(t => t.UpdatedAt).HasColumnName("updated_at").IsRequired();
        builder.Property(t => t.UpdatedBy).HasColumnName("updated_by").IsRequired();

        // Optimistic lock (ADR-013): two HR users saving a version at the same time cannot both get the same versionNo.
        builder.Property(t => t.Version).HasColumnName("version").IsConcurrencyToken().IsRequired();

        builder.HasIndex(t => t.Name).HasDatabaseName("ix_onb_template_name");

        builder.HasMany<TemplateVersion>("_versions").WithOne().HasForeignKey(v => v.TemplateId).OnDelete(DeleteBehavior.Restrict);
        builder.Navigation("_versions").UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Ignore(t => t.Versions);
        builder.Ignore(t => t.LatestVersion);
        builder.Ignore(t => t.DomainEvents);
    }
}

/// <summary>Table <c>onb_template_version</c>: immutable snapshot of one version.</summary>
internal sealed class TemplateVersionConfiguration : IEntityTypeConfiguration<TemplateVersion>
{
    public void Configure(EntityTypeBuilder<TemplateVersion> builder)
    {
        builder.ToTable("onb_template_version");

        builder.HasKey(v => v.Id);
        builder.Property(v => v.Id).HasColumnName("id").UseIdentityByDefaultColumn();
        builder.Property(v => v.TemplateId).HasColumnName("template_id").IsRequired();
        builder.Property(v => v.VersionNo).HasColumnName("version_no").IsRequired();
        builder.Property(v => v.Name).HasColumnName("name").HasMaxLength(OnboardingTemplate.MaxNameLength).IsRequired();
        builder.Property(v => v.PositionGroup).HasColumnName("position_group").HasMaxLength(OnboardingTemplate.MaxScopeLength);
        builder.Property(v => v.DepartmentId).HasColumnName("department_id");
        builder.Property(v => v.Location).HasColumnName("location").HasMaxLength(OnboardingTemplate.MaxScopeLength);
        builder.Property(v => v.ContractType).HasColumnName("contract_type").HasMaxLength(OnboardingTemplate.MaxScopeLength);
        builder.Property(v => v.EffectiveFrom).HasColumnName("effective_from").IsRequired();
        builder.Property(v => v.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(v => v.CreatedBy).HasColumnName("created_by").IsRequired();

        builder.HasIndex(v => new { v.TemplateId, v.VersionNo }).IsUnique().HasDatabaseName("ux_onb_template_version_no");
        builder.HasIndex(v => new { v.TemplateId, v.EffectiveFrom }).IsUnique().HasDatabaseName("ux_onb_template_version_effective");

        builder.HasMany<TemplateStep>("_steps").WithOne().HasForeignKey(s => s.TemplateVersionId).OnDelete(DeleteBehavior.Restrict);
        builder.Navigation("_steps").UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Ignore(v => v.Steps);
        builder.Ignore(v => v.DomainEvents);
    }
}

/// <summary>Table <c>onb_template_step</c>.</summary>
internal sealed class TemplateStepConfiguration : IEntityTypeConfiguration<TemplateStep>
{
    public void Configure(EntityTypeBuilder<TemplateStep> builder)
    {
        builder.ToTable("onb_template_step", t =>
        {
            t.HasCheckConstraint("ck_onb_template_step_phase", "phase IN ('Before','Day1','Week1')");
        });

        builder.HasKey(s => s.Id);
        builder.Property(s => s.Id).HasColumnName("id").UseIdentityByDefaultColumn();
        builder.Property(s => s.TemplateVersionId).HasColumnName("template_version_id").IsRequired();
        builder.Property(s => s.SortOrder).HasColumnName("sort_order").IsRequired();
        builder.Property(s => s.Title).HasColumnName("title").HasMaxLength(200).IsRequired();
        builder.Property(s => s.Phase).HasColumnName("phase").HasConversion<string>().HasMaxLength(16).IsRequired();
        builder.Property(s => s.DayOffset).HasColumnName("day_offset").IsRequired();
        builder.Property(s => s.StartTime).HasColumnName("start_time");
        builder.Property(s => s.EndTime).HasColumnName("end_time");
        builder.Property(s => s.DefaultDepartmentId).HasColumnName("default_department_id");
        builder.Property(s => s.Required).HasColumnName("required").IsRequired();
        builder.Property(s => s.CreatesTicket).HasColumnName("creates_ticket").IsRequired();

        builder.HasIndex(s => new { s.TemplateVersionId, s.SortOrder }).HasDatabaseName("ix_onb_template_step_version_sort");

        builder.HasMany<TemplateOutcome>("_outcomes").WithOne().HasForeignKey(o => o.TemplateStepId).OnDelete(DeleteBehavior.Restrict);
        builder.Navigation("_outcomes").UsePropertyAccessMode(PropertyAccessMode.Field);

        builder.Ignore(s => s.Outcomes);
        builder.Ignore(s => s.DomainEvents);
    }
}

/// <summary>Table <c>onb_template_outcome</c>.</summary>
internal sealed class TemplateOutcomeConfiguration : IEntityTypeConfiguration<TemplateOutcome>
{
    public void Configure(EntityTypeBuilder<TemplateOutcome> builder)
    {
        builder.ToTable("onb_template_outcome");

        builder.HasKey(o => o.Id);
        builder.Property(o => o.Id).HasColumnName("id").UseIdentityByDefaultColumn();
        builder.Property(o => o.TemplateStepId).HasColumnName("template_step_id").IsRequired();
        builder.Property(o => o.SortOrder).HasColumnName("sort_order").IsRequired();
        builder.Property(o => o.Text).HasColumnName("text").HasMaxLength(500).IsRequired();

        builder.Ignore(o => o.DomainEvents);
    }
}
