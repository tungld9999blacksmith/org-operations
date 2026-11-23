using System.Text.Json.Serialization;
using HRM.Onboarding.Domain;

namespace HRM.Onboarding.Common.Bodies;

// Thân yêu cầu HTTP, khớp các schema *Write / *Update trong openapi.yaml.
// Trường bắt buộc đánh [JsonRequired]: thiếu thì STJ trả 400 trước khi vào handler.
// Giờ "HH:mm" đọc từ chuỗi (STJ không đọc TimeOnly dạng "11:00"); sai định dạng → 400 VALIDATION_FAILED.

internal sealed record CreateProcessBody(
    [property: JsonRequired] ProcessType Type,
    [property: JsonRequired] string Name,
    [property: JsonRequired] DateOnly StartDate,
    IReadOnlyList<PersonWriteBody>? People);
// templateId (openapi) chưa có mẫu trong bản này: trường bị bỏ qua.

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
    long? ManagerId)
{
    public PersonPatch ToPatch() => new(FullName, Email, JobTitle, DepartmentId, ManagerId);
}

internal sealed record StepWriteBody(
    [property: JsonRequired] string Title,
    [property: JsonRequired] StepPhase Phase,
    [property: JsonRequired] int DayOffset,
    string? StartTime,
    string? EndTime,
    bool? DeadlineOnly,
    string? Location,
    string? NewHireAction)
{
    public StepDraft ToDraft() => new(
        Title,
        Phase,
        DayOffset,
        TimeParser.Parse(StartTime, nameof(StartTime)),
        TimeParser.Parse(EndTime, nameof(EndTime)),
        DeadlineOnly ?? false,
        Location,
        NewHireAction);
}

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
/// Cập nhật việc chuẩn bị. <c>stepId</c> null nghĩa là không đổi chặng (chưa có cách bỏ liên kết chặng qua API).
/// </summary>
internal sealed record PrepTaskUpdateBody(
    bool? Done,
    PrepAssigneeType? AssigneeType,
    string? AssigneeRef,
    string? NotApplicableReason,
    long? StepId)
{
    public PrepTaskPatch ToPatch() => new(
        Done,
        AssigneeType,
        AssigneeRef,
        NotApplicableReason,
        StepId,
        StepIdProvided: StepId is not null);
}

internal static class TimeParser
{
    /// <summary>Đọc "HH:mm" hoặc trả null khi không có giá trị. Sai định dạng ném BadHttpRequestException (400).</summary>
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

        throw new Microsoft.AspNetCore.Http.BadHttpRequestException($"{field} phải có dạng HH:mm, ví dụ 11:30.");
    }
}
