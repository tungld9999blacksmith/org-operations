namespace HRM.Onboarding.Common;

internal static class OnboardingRoles
{
    public const string OnbHr = "ONB_HR";
    public const string OnbHrAdmin = "ONB_HR_ADMIN";
    public const string NewHire = "NEW_HIRE";
    public const string LineManager = "LINE_MANAGER";
    public const string Buddy = "BUDDY";
    public const string SupportStaff = "SUPPORT_STAFF";
    public const string SupportLead = "SUPPORT_LEAD";

    /// <summary>Order in which the role of an action is recorded when the caller has several.</summary>
    private static readonly string[] ByPriority = [OnbHr, OnbHrAdmin, SupportLead, SupportStaff, LineManager, Buddy, NewHire];

    public static string? Main(ICurrentUser user) => ByPriority.FirstOrDefault(user.IsInRole);
}

/// <summary>Role checks. Scope checks on one case are in <see cref="CaseAccess"/>.</summary>
internal static class OnboardingAccess
{
    public static bool CanManage(ICurrentUser user) => user.IsInRole(OnboardingRoles.OnbHr);

    public static bool CanView(ICurrentUser user) =>
        user.IsInRole(OnboardingRoles.OnbHr) || user.IsInRole(OnboardingRoles.OnbHrAdmin);

    public static bool IsHrAdmin(ICurrentUser user) => user.IsInRole(OnboardingRoles.OnbHrAdmin);

    public static Error Denied(string action) =>
        new(ErrorCodes.AccessDenied, $"Only HR Onboarding can {action}.", null);
}
