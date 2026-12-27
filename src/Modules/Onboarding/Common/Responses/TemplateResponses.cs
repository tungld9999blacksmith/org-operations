using HRM.Onboarding.Domain;
using HRM.Onboarding.Domain.Repositories;

namespace HRM.Onboarding.Common.Responses;

// The shape matches Template and TemplatePage in openapi.yaml.

internal sealed record TemplateResponse(long Id, string Name, int VersionNo, DateOnly EffectiveFrom, int StepCount)
{
    public static TemplateResponse From(OnboardingTemplate template) =>
        new(template.Id, template.Name, template.VersionNo, template.EffectiveFrom, template.LatestVersion.Steps.Count);

    public static TemplateResponse From(TemplateListItem item) =>
        new(item.Id, item.Name, item.VersionNo, item.EffectiveFrom, item.StepCount);
}

internal sealed record TemplatePageResponse(IReadOnlyList<TemplateResponse> Items, PageMeta Meta);
