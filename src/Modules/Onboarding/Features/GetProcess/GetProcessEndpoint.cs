using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Responses;
using HRM.Platform.Abstractions.Endpoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace HRM.Onboarding.Features.GetProcess;

internal sealed class GetProcessEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/onboarding/processes/{processId:long}",
                async (long processId, ISender sender, CancellationToken cancellationToken) =>
                {
                    var result = await sender.Send(new GetProcessQuery(processId), cancellationToken);
                    return result.ToHttpResult();
                })
            .WithName("getProcess")
            .Produces<ProcessDetailResponse>()
            .WithTags("Processes")
            .RequireAuthorization();
}
