namespace HRM.Offboarding.Features.RecordExitInterview;

/// <summary>Records the answers, or that the leaver declined. Operation <c>recordExitInterview</c>.</summary>
internal sealed record RecordExitInterviewCommand(long LeaverId, ExitInterviewBody Body) : ICommand<ExitInterviewStatusResponse>;
