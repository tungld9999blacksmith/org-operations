using HRM.Organization.Interfaces;

namespace HRM.Onboarding.Common;

internal enum OwnerMode
{
    Dept,
    Person,
}

/// <summary>Checks the chosen owner of a step: exists, and is free in the slot of the step (AC-UC-ONB-14).</summary>
internal sealed class StepOwnership(IOrganizationDirectory directory, StepTickets stepTickets)
{
    /// <returns>Null when the owner can be used.</returns>
    public async Task<Error?> CheckAsync(
        OnboardingProcess process, ProcessStep step, OwnerMode mode, long? userId, long? departmentId, bool confirmBusy, string targetPrefix,
        CancellationToken cancellationToken)
    {
        if (mode == OwnerMode.Dept)
        {
            return departmentId is not null && (await directory.ListDepartmentsAsync(cancellationToken)).Any(d => d.Id == departmentId)
                ? null
                : new Error(ErrorCodes.ValidationFailed, "Select a department.", $"{targetPrefix}departmentId");
        }

        if (userId is not { } id || await directory.FindEmployeeAsync(id, cancellationToken) is not { } employee)
        {
            return new Error(ErrorCodes.ValidationFailed, "Select a person.", $"{targetPrefix}userId");
        }

        return !confirmBusy && await IsBusyAsync(process, step, id, cancellationToken)
            ? new Error(ErrorCodes.AssigneeBusy, $"{employee.FullName} is busy at that time. Confirm to assign anyway.", $"{targetPrefix}userId")
            : null;
    }

    public async Task<bool> IsBusyAsync(OnboardingProcess process, ProcessStep step, long userId, CancellationToken cancellationToken) =>
        stepTickets.Slot(process, step) is { } slot
        && (await directory.GetAvailabilityAsync(slot.From, slot.To, null, cancellationToken)).Any(a => a.Employee.UserId == userId && a.IsBusy);
}
