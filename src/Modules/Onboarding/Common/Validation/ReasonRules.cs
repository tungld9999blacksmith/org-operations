namespace HRM.Onboarding.Common.Validation;

internal static class ReasonRules
{
    /// <summary>ReasonRequest in openapi.yaml: 3 to 1000 characters.</summary>
    public static IRuleBuilderOptions<T, string> Reason<T>(this IRuleBuilder<T, string> rule) =>
        rule.Must(r => r is not null && r.Trim().Length is >= 3 and <= 1000).WithMessage("Enter the reason (3 to 1000 characters).");
}
