using HRM.Onboarding.Domain;
using HRM.SharedKernel;

namespace HRM.Onboarding.Common;

/// <summary>Errors shared by the template slices. Messages are in Vietnamese and state what to do.</summary>
internal static class TemplateErrors
{
    public static Error NotFound(long templateId) =>
        new(ErrorCodes.ResourceNotFound, $"Template not found: {templateId}.", null);

    /// <summary>AC-UC-ONB-01: same name + position group + effective date as another template → 409.</summary>
    public static Error Duplicate(TemplateDraft draft) =>
        new(ErrorCodes.BusinessConflict,
            $"Template \"{draft.Name.Trim()}\" already exists for the same position group, effective from {draft.EffectiveFrom:dd/MM/yyyy}. Change the name or the effective date.",
            "name");
}
