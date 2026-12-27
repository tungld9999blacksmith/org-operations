namespace HRM.TicketManagement.Interfaces;

public enum TicketStatus
{
    /// <summary>Sent to a department; waits for the lead to dispatch it.</summary>
    Sent,

    /// <summary>Sent to a person; waits for acceptance (BR-ONB-17).</summary>
    Pending,
    Accepted,

    /// <summary>The department lead assigned it to one person.</summary>
    DeptAssigned,
    Declined,
    Done,
}

public enum TicketKind
{
    Task,

    /// <summary>Issues an asset to every person on the ticket: closing it requires asset codes (BR-ONB-05).</summary>
    Provision,

    /// <summary>Recovers issued assets after a new hire is removed (BR-ONB-12).</summary>
    Recovery,
}

public enum DescriptionSource
{
    Template,
    Ai,
    Manual,
}
