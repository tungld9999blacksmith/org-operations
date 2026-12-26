using System.Text.Json.Serialization;
using HRM.Onboarding.Domain;

namespace HRM.Onboarding.Common.Bodies;

// HTTP request body for createTemplate and updateTemplate, matching TemplateWrite in openapi.yaml.

internal sealed record TemplateWriteBody(
    [property: JsonRequired] string Name,
    string? PositionGroup,
    long? DepartmentId,
    string? Location,
    string? ContractType,
    [property: JsonRequired] DateOnly EffectiveFrom,
    [property: JsonRequired] IReadOnlyList<TemplateStepWriteBody> Steps)
{
    public TemplateDraft ToDraft() => new(
        Name,
        PositionGroup,
        DepartmentId,
        Location,
        ContractType,
        EffectiveFrom,
        Steps.Select(s => s.ToDraft()).ToList());
}

internal sealed record TemplateStepWriteBody(
    [property: JsonRequired] string Title,
    [property: JsonRequired] StepPhase Phase,
    [property: JsonRequired] int DayOffset,
    string? StartTime,
    string? EndTime,
    long? DefaultDepartmentId,
    bool? Required,
    bool? CreatesTicket,
    IReadOnlyList<string>? Outcomes)
{
    public TemplateStepDraft ToDraft() => new(
        Title,
        Phase,
        DayOffset,
        TimeParser.Parse(StartTime, nameof(StartTime)),
        TimeParser.Parse(EndTime, nameof(EndTime)),
        DefaultDepartmentId,
        Required ?? true,
        CreatesTicket ?? false,
        Outcomes ?? []);
}
