using System.Globalization;

namespace HRM.Offboarding.Common;

/// <summary>Reads and checks <c>assigneeRef</c>: the ID of a department or a person.</summary>
internal sealed class AssigneeRefs(IOrganizationDirectory directory)
{
    public async Task<Result<long>> ResolveAsync(bool isDepartment, string? reference, CancellationToken cancellationToken)
    {
        if (long.TryParse(reference, NumberStyles.None, CultureInfo.InvariantCulture, out var id))
        {
            var exists = isDepartment
                ? (await directory.ListDepartmentsAsync(cancellationToken)).Any(d => d.Id == id)
                : await directory.FindEmployeeAsync(id, cancellationToken) is { IsActive: true };
            if (exists)
            {
                return Result.Success(id);
            }
        }

        return Fail.Invalid<long>(isDepartment ? "Select a department." : "Select a person who works here.", "assigneeRef");
    }
}
