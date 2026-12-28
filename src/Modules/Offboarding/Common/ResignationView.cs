namespace HRM.Offboarding.Common;

/// <summary>Builds the response of a resignation request. The context is for the people who decide, not for the employee.</summary>
internal sealed class ResignationView(
    NameBookFactory names, RecoveryPlanner recovery, IExecutionTickets tickets, IEmploymentRecords employments, IOrganizationDirectory directory)
{
    public async Task<ResignationResponse> ToResponseAsync(ResignationRequest request, bool withContext, CancellationToken cancellationToken)
    {
        var book = await names.ForAsync([request.EmployeeId], cancellationToken);
        return new ResignationResponse(
            request.Id, book.Actor(request.EmployeeId, OffboardingRoles.Leaver)!, request.ReasonCode, request.DesiredLwd, request.EarliestLwd,
            request.ApprovedLwd, request.Status, request.CurrentStep is { } step ? ApiNames.Of(step.Role) : null,
            withContext ? await ContextAsync(request.EmployeeId, cancellationToken) : null);
    }

    private async Task<ResignationContextResponse> ContextAsync(long employeeId, CancellationToken cancellationToken)
    {
        var employment = await employments.FindAsync(employeeId, cancellationToken);
        var employee = await directory.FindEmployeeAsync(employeeId, cancellationToken);
        var openTickets = await tickets.ListOpenAsync(null, cancellationToken);
        var assets = await recovery.OpenAssetsAsync(employeeId, employee?.Email, cancellationToken);
        return new ResignationContextResponse(
            openTickets.Count(t => t.AssigneeId == employeeId), assets.Count, employment?.UnusedLeaveDays ?? 0, employment?.TrainingCommitments ?? 0, null);
    }
}
