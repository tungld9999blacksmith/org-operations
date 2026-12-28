namespace HRM.TicketManagement.Interfaces;

/// <summary>Holder reference in the asset ledger. A new hire has no employee ID yet, so the process person ID is used.</summary>
public static class AssetHolder
{
    public static string OnboardingPerson(long personId) => $"ONB_PERSON:{personId}";

    public static string Employee(long employeeId) => $"EMP:{employeeId}";
}
