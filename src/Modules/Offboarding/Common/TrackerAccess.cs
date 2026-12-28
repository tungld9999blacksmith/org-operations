namespace HRM.Offboarding.Common;

internal static class TrackerAccess
{
    /// <summary>Every party of a case. What each of them sees is decided by <see cref="TrackerPrivacy"/>.</summary>
    public static readonly string[] Roles =
    [
        OffboardingRoles.OfbHr, OffboardingRoles.Leaver, OffboardingRoles.LineManager, OffboardingRoles.HandoverReceiver, OffboardingRoles.CbStaff,
        OffboardingRoles.SupportStaff, OffboardingRoles.SupportLead,
    ];
}
