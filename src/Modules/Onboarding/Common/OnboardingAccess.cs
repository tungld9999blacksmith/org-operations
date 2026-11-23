using HRM.Platform.Abstractions.Security;
using HRM.SharedKernel;

namespace HRM.Onboarding.Common;

/// <summary>Vai trò của module Onboarding (openapi.yaml, mục Roles). Vai trò lấy từ người gọi, không từ JWT (ADR-016).</summary>
internal static class OnboardingRoles
{
    public const string OnbHr = "ONB_HR";
    public const string OnbHrAdmin = "ONB_HR_ADMIN";
}

/// <summary>Kiểm quyền cấp operation. Phạm vi dữ liệu chi tiết (team, mentee…) thuộc các sprint sau.</summary>
internal static class OnboardingAccess
{
    /// <summary>Ghi: chỉ HR Onboarding (<c>x-roles: [ONB_HR]</c> của các thao tác sửa).</summary>
    public static bool CanManage(ICurrentUser user) => user.IsInRole(OnboardingRoles.OnbHr);

    /// <summary>Đọc: HR Onboarding và HR Admin.</summary>
    public static bool CanView(ICurrentUser user) =>
        user.IsInRole(OnboardingRoles.OnbHr) || user.IsInRole(OnboardingRoles.OnbHrAdmin);

    public static Error Denied(string action) =>
        new(ErrorCodes.AccessDenied, $"Chỉ HR Onboarding được {action}.", null);
}
