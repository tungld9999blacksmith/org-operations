using System.Text.Json.Serialization;

namespace HRM.Onboarding.Features.RecordAttendance;

/// <summary>Attendance and test scores of a session (BR-ONB-13). Operation <c>recordAttendance</c>.</summary>
internal sealed record RecordAttendanceCommand(long SessionId, IReadOnlyList<AttendanceRecordBody> Records) : ICommand<SessionResponse>;

internal sealed record AttendanceBody([property: JsonRequired] IReadOnlyList<AttendanceRecordBody> Records);

internal sealed record AttendanceRecordBody([property: JsonRequired] long CaseId, [property: JsonRequired] bool Present, decimal? Score);
