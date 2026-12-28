namespace HRM.Offboarding.Features.ScheduleHandoverSession;

/// <summary>Plans a transfer session and checks both calendars. Operation <c>scheduleHandoverSession</c>.</summary>
internal sealed record ScheduleHandoverSessionCommand(long LeaverId, SessionWriteBody Body) : ICommand<HandoverSessionResponse>;
