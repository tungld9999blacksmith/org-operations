namespace HRM.Onboarding.Domain;

/// <summary>Process type: one person or a batch (several people with the same D0). Matches <c>ProcessType</c> in openapi.yaml.</summary>
internal enum ProcessType
{
    Single,
    Batch,
}

/// <summary>Process status: <c>DRAFT → RUNNING → DONE</c> (ENT-ONB-001 section 8). It never goes back to DRAFT.</summary>
internal enum ProcessStatus
{
    Draft,
    Running,
    Done,
}

internal enum PersonStatus
{
    Active,
    Removed,
}

/// <summary>Source of a new hire record. Matches <c>PersonWrite.source</c> in openapi.yaml.</summary>
internal enum PersonSource
{
    Ehiring,
    Excel,
    Ocr,
    Paste,
    Manual,
}

/// <summary>Phase of the step (BEFORE, DAY1, WEEK1).</summary>
internal enum StepPhase
{
    Before,
    Day1,
    Week1,
}

/// <summary>Group of values that differ per person (BR-ONB-18).</summary>
internal enum VariantKind
{
    Device,
    Logistics,
    Documents,
    Department,
}

/// <summary>Party responsible for the preparation task.</summary>
internal enum PrepAssigneeType
{
    Hr,
    User,
    Dept,
    NewHire,
}

/// <summary>Case status of one new hire. Only <c>PREPARING</c> exists in this version; closing a case belongs to a later sprint.</summary>
internal enum CaseStatus
{
    Preparing,
    ReadyDay1,
    Integrating,
    Closed,
    Cancelled,
}

/// <summary>Status of the party that does the step; follows the ticket of the step.</summary>
internal enum StepOwnerStatus
{
    None,
    Sent,
    DeptAssigned,
    Pending,
    Accepted,
    Declined,
}
