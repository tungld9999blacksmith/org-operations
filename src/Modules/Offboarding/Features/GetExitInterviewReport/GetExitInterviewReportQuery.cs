namespace HRM.Offboarding.Features.GetExitInterviewReport;

/// <summary>Anonymous totals; small groups are merged (BR-OFB-16). Operation <c>getExitInterviewReport</c>.</summary>
internal sealed record GetExitInterviewReportQuery(string? Period) : IQuery<ExitReportResponse>;
