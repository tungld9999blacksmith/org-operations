using HRM.Platform.Abstractions.Security;
using HRM.SharedKernel;

namespace HRM.Onboarding.Common;

/// <summary>Roles of the Onboarding module (openapi.yaml, Roles section). Roles come from the caller, not from the JWT (ADR-016).</summary>
internal static class OnboardingRoles
{
    public const string OnbHr = "ONB_HR";
    public const string OnbHrAdmin = "ONB_HR_ADMIN";
}

/// <summary>Checks permission at operation level. Detailed data scope (team, mentee…) belongs to later sprints.</summary>
internal static class OnboardingAccess
{
    /// <summary>Write: HR Onboarding only (<c>x-roles: [ONB_HR]</c> for update operations).</summary>
    public static bool CanManage(ICurrentUser user) => user.IsInRole(OnboardingRoles.OnbHr);

    /// <summary>Read: HR Onboarding and HR Admin.</summary>
    public static bool CanView(ICurrentUser user) =>
        user.IsInRole(OnboardingRoles.OnbHr) || user.IsInRole(OnboardingRoles.OnbHrAdmin);

    public static Error Denied(string action) =>
        new(ErrorCodes.AccessDenied, $"Only HR Onboarding can {action}.", null);
}
