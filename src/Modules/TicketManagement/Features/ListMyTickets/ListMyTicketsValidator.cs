namespace HRM.TicketManagement.Features.ListMyTickets;

internal sealed class ListMyTicketsValidator : AbstractValidator<ListMyTicketsQuery>
{
    internal static readonly Dictionary<string, TimeStatus> TimeStatuses = Enum.GetValues<TimeStatus>()
        .ToDictionary(s => System.Text.Json.JsonNamingPolicy.SnakeCaseUpper.ConvertName(s.ToString()));

    public ListMyTicketsValidator()
    {
        RuleFor(x => x.Box).Must(b => b is TicketBox.Mine or TicketBox.Department).WithMessage("Select MINE or DEPT.");
        RuleFor(x => x.TimeStatus).Must(s => s is null || TimeStatuses.ContainsKey(s)).WithMessage("The time status is not valid.");
        RuleFor(x => x.Page).GreaterThan(0).WithMessage("The page must be at least 1.");
        RuleFor(x => x.PageSize).InclusiveBetween(1, 100).WithMessage("The page size must be from 1 to 100.");
    }
}
