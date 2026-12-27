using HRM.Organization.Interfaces;
using HRM.Platform.Abstractions.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace HRM.Organization.Features.ListDepartments;

/// <summary>Departments for pickers. Any signed-in user may read the names; no personal data is returned.</summary>
internal sealed class ListDepartmentsEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/organization/departments",
                async (IOrganizationDirectory directory, CancellationToken cancellationToken) =>
                    new DepartmentListResponse((await directory.ListDepartmentsAsync(cancellationToken))
                        .Select(d => new DepartmentResponse(d.Id, d.Code, d.Name)).ToList()))
            .WithName("listDepartments")
            .WithTags("Organization")
            .RequireAuthorization();
}

internal sealed record DepartmentListResponse(IReadOnlyList<DepartmentResponse> Items);

internal sealed record DepartmentResponse(long Id, string Code, string Name);
