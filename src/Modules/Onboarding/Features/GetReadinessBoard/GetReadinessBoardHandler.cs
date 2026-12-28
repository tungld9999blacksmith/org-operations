using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Features.GetReadinessBoard;

internal sealed class GetReadinessBoardHandler(
    IProcessRepository processes, IExecutionTickets tickets, CaseItems caseItems, NameBookFactory names, ICurrentUser user, IClock clock,
    WorkSchedule schedule)
    : IRequestHandler<GetReadinessBoardQuery, Result<ReadinessBoardResponse>>
{
    public async Task<Result<ReadinessBoardResponse>> Handle(GetReadinessBoardQuery request, CancellationToken cancellationToken)
    {
        var seesAll = OnboardingAccess.CanView(user);
        if (!seesAll && !user.IsInRole(OnboardingRoles.LineManager))
        {
            return Fail.Denied<ReadinessBoardResponse>("Your role cannot view the readiness board.");
        }

        var running = await processes.ListRunningAsync(cancellationToken);
        var cases = running
            .SelectMany(p => p.Cases.Where(c => c.IsActive).Select(c => (Process: p, Case: c, Person: p.PersonOf(c))))
            .Where(x => seesAll || x.Person.ManagerId == user.UserId)
            .OrderBy(x => x.Process.StartDate).ThenBy(x => x.Case.Id)
            .ToList();
        var scope = cases.Select(x => x.Process).Distinct().ToList();
        var teamIds = cases.Select(x => x.Person.Id).ToHashSet();

        var items = await caseItems.ForAsync(scope, cases.Select(x => x.Case).ToList(), cancellationToken);
        var openTickets = (await tickets.ListOpenAsync(StepTickets.Modules, cancellationToken)).Where(t => seesAll || t.PersonIds.Any(teamIds.Contains)).ToList();

        // Recovery tickets can belong to a process that has no active case left: HR still has to see them.
        var workScope = seesAll ? running : scope;
        var wanted = TimeStatus.Overdue;
        if (request.TimeStatus is not null)
        {
            ApiNames.TryParse(request.TimeStatus, out wanted);
        }

        var now = clock.UtcNow;
        var work = workScope.SelectMany(p => WorkItems.Open(p, openTickets))
            .Select(i => (Item: i, Status: TimeStatusCalculator.Calculate(i.DueAt, null, now, schedule.DueSoonWindow)))
            .Where(x => x.Status == wanted)
            .OrderBy(x => x.Item.DueAt)
            .ToList();
        var book = await names.ForAsync(workScope, work.Select(x => x.Item.Holder.UserId), cancellationToken);

        return Result<ReadinessBoardResponse>.Success(new ReadinessBoardResponse(
            cases.Select(x => new BoardCaseResponse(x.Case.Id, x.Person.FullName, x.Process.StartDate, CaseEvaluator.IsReady(items[x.Case.Id]),
                items[x.Case.Id].Where(i => i is { DayOne: true, IsDone: false }).Select(i => $"{i.Code} · {i.Title}").ToList())).ToList(),
            work.Select(x => new OverdueItemResponse(x.Item.Kind, x.Item.Ref, x.Item.Title, book.Holder(x.Item.Holder), x.Item.Process.Name,
                x.Item.DueAt, x.Status, null)).ToList()));
    }
}
