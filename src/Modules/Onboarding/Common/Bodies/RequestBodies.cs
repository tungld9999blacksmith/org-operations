using System.Text.Json.Serialization;
using HRM.Onboarding.Domain;

namespace HRM.Onboarding.Common.Bodies;

// HTTP request body, matching the *Write / *Update schemas in openapi.yaml.
// Required fields are marked [JsonRequired]: if missing, STJ returns 400 before the handler runs.
// Times "HH:mm" are read from a string (STJ does not read TimeOnly values such as "11:00"); wrong format → 400 VALIDATION_FAILED.

internal sealed record CreateProcessBody(
    [property: JsonRequired] ProcessType Type,
    [property: JsonRequired] string Name,
    [property: JsonRequired] DateOnly StartDate,
    IReadOnlyList<PersonWriteBody>? People,
    long? TemplateId);

internal sealed record ProcessUpdateBody(string? Name, int? Version);

internal sealed record StartDateChangeBody([property: JsonRequired] DateOnly StartDate, int? Version);

internal sealed record PeopleAddBody([property: JsonRequired] IReadOnlyList<PersonWriteBody> People);

internal sealed record ReasonBody([property: JsonRequired] string Reason);

internal sealed record PersonWriteBody(
    [property: JsonRequired] string FullName,
    string? Email,
    string? JobTitle,
    long? DepartmentId,
    long? ManagerId,
    PersonSource? Source)
{
    public PersonDraft ToDraft() => new(FullName, Email, JobTitle, DepartmentId, ManagerId, Source ?? PersonSource.Manual);
}

internal sealed record PersonUpdateBody(
    string? FullName,
    string? Email,
    string? JobTitle,
    long? DepartmentId,
    long? ManagerId,
    string? Phone)
{
    public PersonPatch ToPatch() => new(FullName, Email, JobTitle, DepartmentId, ManagerId, Phone);
}

internal sealed record StepWriteBody(
    [property: JsonRequired] string Title,
    [property: JsonRequired] StepPhase Phase,
    [property: JsonRequired] int DayOffset,
    string? StartTime,
    string? EndTime,
    bool? DeadlineOnly,
    string? Location,
    string? NewHireAction,
    IReadOnlyList<long>? DocumentIds,
    int? Version)
{
    public StepDraft ToDraft() => new(
        Title,
        Phase,
        DayOffset,
        TimeParser.Parse(StartTime, nameof(StartTime)),
        TimeParser.Parse(EndTime, nameof(EndTime)),
        DeadlineOnly ?? false,
        Location,
        NewHireAction,
        DocumentIds: DocumentIds);
}

/// <summary>Who does a step: a person or a department (<c>StepOwnerWrite</c>).</summary>
internal sealed record StepOwnerBody([property: JsonRequired] OwnerMode Mode, long? DepartmentId, long? UserId, bool? ConfirmBusy);

internal sealed record VariantValueBody([property: JsonRequired] long PersonId, [property: JsonRequired] string Value);

internal sealed record VariantsWriteBody(
    [property: JsonRequired] VariantKind Kind,
    [property: JsonRequired] IReadOnlyList<VariantValueBody> Values)
{
    public IReadOnlyList<(long PersonId, string Value)> ToValues() =>
        Values.Select(v => (v.PersonId, v.Value)).ToList();
}

internal sealed record PrepTaskWriteBody(
    [property: JsonRequired] string Text,
    PrepAssigneeType? AssigneeType,
    string? AssigneeRef,
    int? DueOffset,
    long? StepId)
{
    public PrepTaskDraft ToDraft() => new(Text, AssigneeType ?? PrepAssigneeType.Hr, AssigneeRef, DueOffset, StepId);
}

/// <summary>
/// Updates a preparation task. <c>stepId</c> null means the step does not change (there is no API way to unlink a step yet).
/// </summary>
internal sealed record PrepTaskUpdateBody(
    bool? Done,
    PrepAssigneeType? AssigneeType,
    string? AssigneeRef,
    string? NotApplicableReason,
    long? StepId,
    string? Note)
{
    public PrepTaskPatch ToPatch() => new(
        Done,
        AssigneeType,
        AssigneeRef,
        NotApplicableReason,
        StepId,
        StepIdProvided: StepId is not null,
        Note);
}

internal static class TimeParser
{
    /// <summary>Reads "HH:mm" or returns null when there is no value. A wrong format throws BadHttpRequestException (400).</summary>
    public static TimeOnly? Parse(string? value, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return null;
        }

        if (TimeOnly.TryParseExact(value, "HH:mm", System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out var time))
        {
            return time;
        }

        throw new Microsoft.AspNetCore.Http.BadHttpRequestException($"{field} must use the HH:mm format, for example 11:30.");
    }
}
