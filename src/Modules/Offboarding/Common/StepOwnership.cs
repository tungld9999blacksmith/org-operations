namespace HRM.Offboarding.Common;

/// <summary>Checks the chosen owner of a step: exists, still works here, and is free in the time slot (AC-UC-OFB-11).</summary>
internal sealed class StepOwnership(IOrganizationDirectory directory, StepTickets stepTickets)
{
    /// <returns>Null when the owner can be used.</returns>
    public async Task<Error?> CheckAsync(
        OffboardingProcess process, OffboardingStep step, StepOwnerBody owner, string prefix, CancellationToken cancellationToken)
    {
        if (owner.Mode == OwnerMode.Dept)
        {
            return owner.DepartmentId is not null && (await directory.ListDepartmentsAsync(cancellationToken)).Any(d => d.Id == owner.DepartmentId)
                ? null
                : new Error(ErrorCodes.ValidationFailed, "Select a department.", $"{prefix}departmentId");
        }

        if (owner.UserId is not { } id || await directory.FindEmployeeAsync(id, cancellationToken) is not { IsActive: true } employee)
        {
            return new Error(ErrorCodes.ValidationFailed, "Select a person who works here.", $"{prefix}userId");
        }

        if (process.CurrentLeavers.Any(l => l.EmployeeId == id))
        {
            return new Error(ErrorCodes.ValidationFailed, "A leaver of this case cannot own a step. Select somebody else.", $"{prefix}userId");
        }

        return owner.ConfirmBusy != true && await stepTickets.IsBusyAsync(process, step, id, cancellationToken)
            ? new Error(ErrorCodes.AssigneeBusy, $"{employee.FullName} is busy at that time. Confirm to assign anyway.", $"{prefix}userId")
            : null;
    }
}
