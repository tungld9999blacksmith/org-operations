namespace HRM.Offboarding.Domain;

internal enum ResignationReason
{
    Resignation,
    ContractEnd,
    ProbationFailed,
    MutualAgreement,
    CompanyTermination,
    Retirement,
    EntityTransfer,
    Abandonment,
}

internal enum OffboardingType
{
    Single,
    Batch,
}

internal enum OffboardingStatus
{
    Draft,
    Running,

    /// <summary>The last working day has passed; settlement and closing are left.</summary>
    AwaitingSettlement,
    Closed,
    ClosedWithOutstanding,
    Cancelled,
}

internal enum LeaverSource
{
    ApprovedRequest,
    ManagerProposal,
    Excel,
    Manual,
}

internal enum LeaverStatus
{
    /// <summary>The case is open. One open case for each employee.</summary>
    Active,

    /// <summary>Taken out of the case, for example when the resignation was withdrawn (BR-OFB-04).</summary>
    Removed,

    /// <summary>The case is closed.</summary>
    Left,
}

internal enum OffboardingPhase
{
    BeforeLwd,
    Lwd,
    AfterLwd,
}

internal enum StepPurpose
{
    General,
    Recovery,
    AccountLock,
    Clearance,
}

internal enum StepOwnerStatus
{
    None,
    Sent,
    DeptAssigned,
    Pending,
    Accepted,
    Declined,
}

internal enum OutcomeAssigneeType
{
    Dept,
    User,
    Leaver,
}

internal enum PrepAssigneeType
{
    Hr,
    Manager,
    Leaver,
    Dept,
    User,
}
