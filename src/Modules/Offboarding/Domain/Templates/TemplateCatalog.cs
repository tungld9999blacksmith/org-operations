namespace HRM.Offboarding.Domain.Templates;

/// <summary>
/// The checklist OF-01 to OF-18 (offboarding/01-requirements.md, section 8). Handover, exit interview, settlement and closing have their
/// own operations and are not repeated as steps. Changing a row needs a new migration.
/// </summary>
internal static class TemplateCatalog
{
    public const string HrDepartment = "HR";

    internal sealed record Row(
        string Title, OffboardingPhase Phase, int Offset, StepPurpose Purpose, string Location, string? Department, string Outcome,
        OutcomeAssigneeType Assignee = OutcomeAssigneeType.Dept, string? LeaverAction = null);

    private static readonly Row Announce = new("Tell the team and partners", OffboardingPhase.BeforeLwd, -5, StepPurpose.General, "Online", null,
        "The team and the partners know the last working day and the new contact");

    private static readonly Row PrepareReturn = new("Prepare the assets to return", OffboardingPhase.BeforeLwd, -1, StepPurpose.General, "Workplace",
        null, "Personal data removed and assets ready to return", OutcomeAssigneeType.Leaver, "Remove personal data and collect the assets");

    private static readonly Row Finance = new("Confirm advances and debts", OffboardingPhase.BeforeLwd, -3, StepPurpose.Clearance, "Accounting", "FIN",
        "Advances and debts confirmed");

    private static readonly Row Training = new("Confirm training commitments", OffboardingPhase.BeforeLwd, -3, StepPurpose.Clearance, "L&D", "LND",
        "Training commitments and repayments confirmed");

    private static readonly Row Equipment = new("Take back work equipment", OffboardingPhase.Lwd, 0, StepPurpose.Recovery, "IT service desk", "IT",
        "Every device is received and its condition is recorded", LeaverAction: "Bring the laptop and other devices");

    private static readonly Row Accounts = new("Lock accounts and email, take back licenses", OffboardingPhase.Lwd, 0, StepPurpose.AccountLock, "Online",
        "IT", "Every account is locked");

    private static readonly Row Ownership = new("Transfer ownership of documents, groups and repositories", OffboardingPhase.Lwd, 0, StepPurpose.General,
        "Online", "IT", "The new owners have access");

    private static readonly Row Cards = new("Take back cards, parking pass, uniform and locker", OffboardingPhase.Lwd, 0, StepPurpose.Recovery,
        "Administration desk", "ADM", "Cards, uniform and locker are received", LeaverAction: "Return cards, uniform and the locker key");

    private static readonly Row Papers = new("Issue the decision and return original papers", OffboardingPhase.Lwd, 0, StepPurpose.General, "HR office",
        null, "The decision and the handover minutes are issued and the originals are returned");

    private static readonly Row Timesheet = new("Close the timesheet and unused leave", OffboardingPhase.AfterLwd, 3, StepPurpose.General, "Online", "CNB",
        "The timesheet and the leave balance are closed");

    private static readonly Row Insurance = new("Close the social insurance book", OffboardingPhase.AfterLwd, 14, StepPurpose.General, "Online", "CNB",
        "The insurance period is confirmed and the book is returned");

    internal static readonly (long Id, string Name, ResignationReason[] Reasons, Row[] Steps)[] Templates =
    [
        (1, "Standard departure", [ResignationReason.Resignation, ResignationReason.ContractEnd, ResignationReason.MutualAgreement, ResignationReason.EntityTransfer],
            [Announce, Finance, Training, PrepareReturn, Equipment, Accounts, Ownership, Cards, Papers, Timesheet, Insurance]),
        (2, "Probation not passed", [ResignationReason.ProbationFailed],
            [Finance, PrepareReturn, Equipment, Accounts, Ownership, Cards, Papers, Timesheet]),
        (3, "Retirement", [ResignationReason.Retirement],
            [Announce, Finance, Training, PrepareReturn, Equipment, Accounts, Ownership, Cards, Papers, Timesheet, Insurance]),
        (4, "Company termination", [ResignationReason.CompanyTermination],
            [Finance, Training, Accounts, Equipment, Ownership, Cards, Papers, Timesheet, Insurance]),
        (5, "Job abandonment", [ResignationReason.Abandonment],
            [Accounts, Finance, Training, Equipment, Ownership, Cards, Papers, Timesheet, Insurance]),
    ];
}
