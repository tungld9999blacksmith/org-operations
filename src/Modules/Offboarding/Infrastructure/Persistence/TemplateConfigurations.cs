using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace HRM.Offboarding.Infrastructure.Persistence;

internal sealed class OffboardingTemplateConfiguration : IEntityTypeConfiguration<OffboardingTemplate>
{
    public void Configure(EntityTypeBuilder<OffboardingTemplate> builder)
    {
        builder.Ignore(t => t.Steps);
        builder.MapTable("ofb_template");
        builder.Property(t => t.Name).HasMaxLength(200);
        builder.Property(t => t.DefaultForReasons).HasMaxLength(300);
        builder.HasChildren<OffboardingTemplate, OffboardingTemplateStep>("_steps", nameof(OffboardingTemplateStep.TemplateId));
        builder.HasData(TemplateCatalog.Templates.Select(t => new { t.Id, t.Name, DefaultForReasons = string.Join(',', t.Reasons) }));
    }
}

internal sealed class OffboardingTemplateStepConfiguration : IEntityTypeConfiguration<OffboardingTemplateStep>
{
    public void Configure(EntityTypeBuilder<OffboardingTemplateStep> builder)
    {
        builder.MapTable("ofb_template_step");
        builder.Property(s => s.Title).HasMaxLength(OffboardingStep.MaxTitleLength);
        builder.Property(s => s.Location).HasMaxLength(200);
        builder.Property(s => s.DepartmentCode).HasMaxLength(20);
        builder.Property(s => s.Outcome).HasMaxLength(OffboardingOutcome.MaxTextLength);
        builder.Property(s => s.LeaverAction).HasMaxLength(500);
        builder.HasData(TemplateCatalog.Templates.SelectMany(t => t.Steps.Select((s, index) => new
        {
            Id = (t.Id * 100) + index + 1,
            TemplateId = t.Id,
            SortOrder = index + 1,
            s.Title,
            s.Phase,
            LwdOffset = s.Offset,
            s.Purpose,
            s.Location,
            DepartmentCode = s.Department,
            s.Outcome,
            OutcomeAssignee = s.Assignee,
            s.LeaverAction,
        })));
    }
}
