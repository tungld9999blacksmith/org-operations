using HRM.Onboarding.Common.Responses;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.ListProcesses;

/// <summary>Paged list of processes. <c>TimeStatus</c> currently accepts only <c>OVERDUE</c>. Operation <c>listProcesses</c>.</summary>
internal sealed record ListProcessesQuery(string? Status, string? TimeStatus, int Page, int PageSize) : IQuery<ProcessPageResponse>;
