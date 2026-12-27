using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Bodies;
using HRM.Platform.Abstractions.Endpoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace HRM.Onboarding.Features.UpdateProcess;

internal sealed class UpdateProcessEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapMethods("/onboarding/processes/{processId:long}", ["PATCH"],
                async (long processId, ProcessUpdateBody body, ISender sender, CancellationToken cancellationToken) =>
                {
                    var result = await sender.Send(new UpdateProcessCommand(processId, body.Name, body.Version), cancellationToken);
                    return result.ToHttpResult();
                })
            .WithName("updateProcess")
            .WithTags("Processes")
            .Produces<ProcessDetailResponse>()
            .RequireAuthorization();
}
