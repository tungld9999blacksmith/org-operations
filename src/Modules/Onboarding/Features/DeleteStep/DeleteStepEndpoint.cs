using HRM.Onboarding.Common;
using HRM.Platform.Abstractions.Endpoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace HRM.Onboarding.Features.DeleteStep;

internal sealed class DeleteStepEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapDelete("/onboarding/processes/{processId:long}/steps/{stepId:long}",
                async (long processId, long stepId, ISender sender, CancellationToken cancellationToken) =>
                {
                    var result = await sender.Send(new DeleteStepCommand(processId, stepId), cancellationToken);
                    return result.ToHttpResult(_ => Results.NoContent());
                })
            .WithName("deleteStep")
            .WithTags("Processes")
            .Produces(StatusCodes.Status204NoContent)
            .RequireAuthorization();
}
