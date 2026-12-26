using HRM.Onboarding.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Onboarding.Infrastructure.Persistence;

/// <summary>Table <c>onb_process</c> (ENT-ONB-001). Collections are private fields; EF reads them through the fields to keep encapsulation.</summary>
internal sealed class OnboardingProcessConfiguration : IEntityTypeConfiguration<OnboardingProcess>
{
    public void Configure(EntityTypeBuilder<OnboardingProcess> builder)
    {
        builder.ToTable("onb_process", t =>
        {
            t.HasCheckConstraint("ck_onb_process_type", "type IN ('Single','Batch')");
            t.HasCheckConstraint("ck_onb_process_status", "status IN ('Draft','Running','Done')");
            t.HasCheckConstraint("ck_onb_process_published", "status = 'Draft' OR published_at IS NOT NULL");
            t.HasCheckConstraint("ck_onb_process_template", "(template_id IS NULL) = (template_version_no IS NULL)");
        });

        builder.HasKey(p => p.Id);
        builder.Property(p => p.Id).HasColumnName("id").UseIdentityByDefaultColumn();

        builder.Property(p => p.Code).HasColumnName("code").HasMaxLength(16).IsRequired();
        builder.HasIndex(p => p.Code).IsUnique().HasDatabaseName("ux_onb_process_code");

        builder.Property(p => p.Name).HasColumnName("name").HasMaxLength(OnboardingProcess.MaxNameLength).IsRequired();
        builder.Property(p => p.Type).HasColumnName("type").HasConversion<string>().HasMaxLength(16).IsRequired();
        builder.Property(p => p.StartDate).HasColumnName("start_date").IsRequired();
        builder.Property(p => p.Status).HasColumnName("status").HasConversion<string>().HasMaxLength(16).IsRequired();
        builder.Property(p => p.PublishedAt).HasColumnName("published_at");
        builder.Property(p => p.TemplateId).HasColumnName("template_id");
        builder.Property(p => p.TemplateVersionNo).HasColumnName("template_version_no");
        builder.HasOne<OnboardingTemplate>().WithMany().HasForeignKey(p => p.TemplateId).OnDelete(DeleteBehavior.Restrict);

        builder.Property(p => p.CreatedAt).HasColumnName("created_at").IsRequired();
        builder.Property(p => p.CreatedBy).HasColumnName("created_by").IsRequired();
        builder.Property(p => p.UpdatedAt).HasColumnName("updated_at").IsRequired();
        builder.Property(p => p.UpdatedBy).HasColumnName("updated_by").IsRequired();

        // Optimistic lock (ADR-013): each save increments version; saving with an old version is rejected (409).
        builder.Property(p => p.Version).HasColumnName("version").IsConcurrencyToken().IsRequired();

        builder.HasIndex(p => new { p.Status, p.StartDate }).HasDatabaseName("ix_onb_process_status_start_date");

        builder.HasMany<ProcessPerson>("_people").WithOne().HasForeignKey(p => p.ProcessId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany<ProcessStep>("_steps").WithOne().HasForeignKey(s => s.ProcessId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany<PrepTask>("_prepTasks").WithOne().HasForeignKey(t => t.ProcessId).OnDelete(DeleteBehavior.Restrict);
        builder.HasMany<OnboardingCase>("_cases").WithOne().HasForeignKey(c => c.ProcessId).OnDelete(DeleteBehavior.Restrict);

        foreach (var field in new[] { "_people", "_steps", "_prepTasks", "_cases" })
        {
            builder.Navigation(field).UsePropertyAccessMode(PropertyAccessMode.Field);
        }

        builder.Ignore(p => p.People);
        builder.Ignore(p => p.Steps);
        builder.Ignore(p => p.PrepTasks);
        builder.Ignore(p => p.Cases);
        builder.Ignore(p => p.ActivePeople);
        builder.Ignore(p => p.ActiveSteps);
        builder.Ignore(p => p.IsDraft);
        builder.Ignore(p => p.DomainEvents);
    }
}
