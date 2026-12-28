using HRM.Assets.Interfaces;
using HRM.Offboarding.Interfaces;
using Microsoft.Extensions.Options;

namespace HRM.Offboarding.Common;

/// <summary>Finds departments by the codes in the settings. A code that does not exist is a setup problem, reported to HR.</summary>
internal sealed class Departments(IOrganizationDirectory directory, IOptions<OffboardingOptions> options)
{
    private static readonly string[] DefaultClearance =
    [
        DepartmentCodes.Accounting, DepartmentCodes.LearningAndDevelopment, DepartmentCodes.Administration, DepartmentCodes.InformationTechnology,
    ];

    private IReadOnlyList<DepartmentInfo>? _all;

    public IReadOnlyList<string> ClearanceCodes =>
        options.Value.ClearanceDepartments.Count > 0 ? options.Value.ClearanceDepartments.Distinct().ToList() : DefaultClearance;

    public string ReturnCode(string assetKind) =>
        options.Value.ReturnDepartments.TryGetValue(assetKind, out var code) ? code
        : assetKind == AssetKinds.Equipment ? DepartmentCodes.InformationTechnology
        : DepartmentCodes.Administration;

    public async Task<DepartmentInfo?> FindAsync(string code, CancellationToken cancellationToken) =>
        (await AllAsync(cancellationToken)).FirstOrDefault(d => d.Code == code);

    public async Task<DepartmentInfo?> FindAsync(long id, CancellationToken cancellationToken) =>
        (await AllAsync(cancellationToken)).FirstOrDefault(d => d.Id == id);

    public async Task<IReadOnlyList<DepartmentInfo>> AllAsync(CancellationToken cancellationToken) =>
        _all ??= await directory.ListDepartmentsAsync(cancellationToken);

    public static Error Missing(string code) => new(ErrorCodes.BusinessConflict,
        $"The department with code {code} does not exist. Ask an administrator to check the offboarding settings.", $"department:{code}");
}
