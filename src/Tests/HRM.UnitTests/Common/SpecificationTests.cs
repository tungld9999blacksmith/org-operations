using HRM.Common.Specifications;

namespace HRM.UnitTests.Common;

public sealed class SpecificationTests
{
    private sealed class PendingTicketsSpec : Specification<TestTicket>
    {
        public PendingTicketsSpec(string? sort = null, int page = 0, int pageSize = 0)
        {
            Where(t => t.Status == TestTicketStatus.Pending);
            OrderByFields(sort);
            if (page > 0)
            {
                ApplyPage(page, pageSize);
            }
        }
    }

    private sealed class HighPrioritySpec : Specification<TestTicket>
    {
        public HighPrioritySpec() => Where(t => t.Priority == 2);
    }

    private readonly List<TestTicket> _rows = TestTickets.Create();

    [Fact]
    public void Composites_rebind_parameters_and_evaluate_in_memory()
    {
        var pending = new PendingTicketsSpec();
        var high = new HighPrioritySpec();

        Assert.Equal(_rows.Count(t => t.Status == TestTicketStatus.Pending && t.Priority == 2), _rows.Count((pending & high).IsSatisfiedBy));
        Assert.Equal(_rows.Count(t => t.Status == TestTicketStatus.Pending || t.Priority == 2), _rows.Count(pending.Or(high).IsSatisfiedBy));
        Assert.Equal(_rows.Count(t => t.Status != TestTicketStatus.Pending), _rows.Count((!pending).IsSatisfiedBy));
    }

    [Fact]
    public async Task Repository_applies_criteria_ordering_and_paging()
    {
        var repo = new InMemoryTicketRepository(_rows);
        var spec = new PendingTicketsSpec("-createdAt,id", page: 2, pageSize: 2);

        var expected = _rows.Where(t => t.Status == TestTicketStatus.Pending)
            .OrderByDescending(t => t.CreatedAt).ThenBy(t => t.Id)
            .Skip(2).Take(2).Select(t => t.Id);

        Assert.Equal(expected, (await repo.ListAsync(spec)).Select(t => t.Id));
        Assert.Equal(_rows.Count(t => t.Status == TestTicketStatus.Pending), await repo.CountAsync(spec));
    }
}
