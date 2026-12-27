using HRM.Onboarding.Common;
using HRM.Platform.Abstractions.Endpoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace HRM.Onboarding.Features.PublishProcess;

internal sealed class PublishProcessEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/processes/{processId:long}/publish",
                async (long processId, ISender sender, CancellationToken cancellationToken) =>
                {
                    var result = await sender.Send(new PublishProcessCommand(processId), cancellationToken);
                    return result.ToHttpResult();
                })
            .WithName("publishProcess")
            .WithTags("Processes")
            .Produces<ProcessDetailResponse>()
            .RequireAuthorization();
}
