using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Responses;
using HRM.Platform.Abstractions.Endpoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace HRM.Onboarding.Features.ListProcesses;

internal sealed class ListProcessesEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/onboarding/processes",
                async (string? status, string? timeStatus, int? page, int? pageSize, ISender sender, CancellationToken cancellationToken) =>
                {
                    var query = new ListProcessesQuery(status, timeStatus, page ?? 1, pageSize ?? 20);
                    var result = await sender.Send(query, cancellationToken);
                    return result.ToHttpResult();
                })
            .WithName("listProcesses")
            .Produces<ProcessPageResponse>()
            .WithTags("Processes")
            .RequireAuthorization();
}
