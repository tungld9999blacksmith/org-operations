namespace HRM.TicketManagement.Features.ListMyTickets;

internal sealed class ListMyTicketsHandler(
    IExecutionTicketRepository tickets, TicketScope scope, TicketViews views, ICurrentUser user, IClock clock, TicketClock ticketClock)
    : IRequestHandler<ListMyTicketsQuery, Result<ExecutionTicketPageResponse>>
{
    public async Task<Result<ExecutionTicketPageResponse>> Handle(ListMyTicketsQuery request, CancellationToken cancellationToken)
    {
        if (!TicketRoles.Handlers.Any(user.IsInRole))
        {
            return Denied("Your role has no ticket inbox.");
        }

        var byDepartment = request.Box == TicketBox.Department;
        var departmentId = byDepartment ? await scope.LedDepartmentAsync(cancellationToken) : null;
        if (byDepartment && departmentId is null)
        {
            return Denied("Only the lead of a department can view the department inbox.");
        }

        TimeStatus? timeStatus = request.TimeStatus is null ? null : ListMyTicketsValidator.TimeStatuses[request.TimeStatus];
        var (items, total) = await tickets.SearchAsync(
            new TicketSearch(byDepartment ? null : user.UserId, departmentId, timeStatus, clock.UtcNow, ticketClock.DueSoonWindow,
                request.Page, request.PageSize), cancellationToken);
        return Result<ExecutionTicketPageResponse>.Success(new ExecutionTicketPageResponse(
            await views.ToResponsesAsync(items, cancellationToken), PageMeta.Of(request.Page, request.PageSize, total)));
    }

    private static Result<ExecutionTicketPageResponse> Denied(string message) =>
        Result<ExecutionTicketPageResponse>.Failure(ErrorCodes.AccessDenied, TicketRoles.Denied(message));
}
