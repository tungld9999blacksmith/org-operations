namespace HRM.Offboarding.Features.ListOffboardings;

/// <summary>Cases by last working day, with overdue steps and the payment deadline. Operation <c>listOffboardings</c>.</summary>
internal sealed record ListOffboardingsQuery(string? Status, string? TimeStatus, int Page, int PageSize) : IQuery<CasePageResponse>;
