namespace HRM.Offboarding.Features.ChangeLastWorkingDay;

/// <summary>Moves the last working day and every deadline that depends on it (AC-UC-OFB-15). Operation <c>changeLastWorkingDay</c>.</summary>
internal sealed record ChangeLastWorkingDayCommand(long CaseId, LwdChangeBody Body) : ICommand<LwdChangeResponse>;
