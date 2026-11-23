using HRM.Onboarding.Common.Responses;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.ListProcesses;

/// <summary>Danh sách process có phân trang. <c>TimeStatus</c> hiện chỉ nhận <c>OVERDUE</c>. Operation <c>listProcesses</c>.</summary>
internal sealed record ListProcessesQuery(string? Status, string? TimeStatus, int Page, int PageSize) : IQuery<ProcessPageResponse>;
