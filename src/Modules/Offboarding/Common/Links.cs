namespace HRM.Offboarding.Common;

/// <summary>Pages of the web app used in notifications.</summary>
internal static class Links
{
    public const string LeaverHome = "/my-offboarding";
    public const string HandoverInbox = "/handover/inbox";

    public static string Case(long processId) => $"/offboarding/cases/{processId}";

    public static string Resignation(long id) => $"/resignations/{id}";
}
