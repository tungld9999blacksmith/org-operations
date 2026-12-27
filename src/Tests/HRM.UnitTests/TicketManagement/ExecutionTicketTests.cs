using HRM.SharedKernel;
using HRM.TicketManagement.Domain;
using HRM.TicketManagement.Interfaces;

namespace HRM.UnitTests.TicketManagement;

public class ExecutionTicketTests
{
    private static readonly DateTimeOffset Now = new(2026, 11, 23, 2, 0, 0, TimeSpan.Zero);

    private static ExecutionTicket Ticket(long? assignee = 60, long? department = null, TicketKind kind = TicketKind.Provision) =>
        new("TK-1", new TicketRequest("ONBOARDING", 21, 1, "Batch 01/12/2026", kind, "Prepare laptop", "Two laptops", DescriptionSource.Template, null,
            assignee, department, Now.AddDays(5), null, null, null,
            [new TicketPersonRequest(11, "Nguyễn Hoàng Nam", null, null), new TicketPersonRequest(12, "Trần Thu Hà", null, null)]),
            Now.AddDays(1), 7, Now);

    [Fact]
    public void A_ticket_goes_to_one_person_or_one_department()
    {
        Assert.Throws<ArgumentException>(() => Ticket(60, 32));
        Assert.Throws<ArgumentException>(() => Ticket(null, null));
        Assert.Equal(TicketStatus.Pending, Ticket().Status);
        Assert.Equal(TicketStatus.Sent, Ticket(null, 32).Status);
    }

    [Fact]
    public void A_department_ticket_is_dispatched_before_it_is_completed()
    {
        var ticket = Ticket(null, 32, TicketKind.Task);
        Assert.Equal(ErrorCodes.BusinessConflict, ticket.Accept(60, Now).ErrorCode);
        Assert.Equal(ErrorCodes.BusinessConflict, ticket.Complete([], null, 60, Now).ErrorCode);

        Assert.True(ticket.Dispatch(61, "Lê Minh Khang", 60, Now).IsSuccess);
        Assert.True(ticket.Complete([], null, 61, Now).IsSuccess);

        Assert.Equal(ErrorCodes.TicketAlreadyClosed, ticket.Progress("Late note", 61, Now).ErrorCode);
    }

    [Fact]
    public void A_provision_ticket_needs_one_different_asset_code_for_each_person()
    {
        var ticket = Ticket();
        ticket.Accept(60, Now);

        var missing = ticket.Complete([(11, "LT-001")], null, 60, Now);
        Assert.Equal(ErrorCodes.AssetCodeRequired, missing.ErrorCode);
        Assert.Equal("person:12", missing.Errors.Single().Target);
        Assert.Equal(ErrorCodes.ValidationFailed, ticket.Complete([(11, "LT-001"), (12, "lt-001 ")], null, 60, Now).ErrorCode);
        Assert.Equal(ErrorCodes.ValidationFailed, ticket.Complete([(11, "LT-001"), (99, "LT-002")], null, 60, Now).ErrorCode);
        Assert.All(ticket.People, p => Assert.Null(p.AssetCode));

        Assert.True(ticket.Complete([(11, " lt-001"), (12, "LT-002")], null, 60, Now).IsSuccess);
        Assert.Equal(["LT-001", "LT-002"], ticket.People.Select(p => p.AssetCode));
        Assert.Equal(Now, ticket.ClosedAt);
    }

    [Fact]
    public void Removing_the_last_person_cancels_the_ticket()
    {
        var ticket = Ticket();
        ticket.RemovePerson(11, "Declined the offer", 7, Now);
        Assert.False(ticket.IsClosed);

        ticket.RemovePerson(12, "Declined the offer", 7, Now);

        Assert.Equal(TicketStatus.Declined, ticket.Status);
        Assert.Equal(TicketAction.Cancelled, ticket.History.Last().Action);
    }
}
