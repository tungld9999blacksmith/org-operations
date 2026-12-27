using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Bodies;
using HRM.Platform.Abstractions.Endpoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace HRM.Onboarding.Features.UpdateStep;

internal sealed class UpdateStepEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPut("/onboarding/processes/{processId:long}/steps/{stepId:long}",
                async (long processId, long stepId, StepWriteBody body, ISender sender, CancellationToken cancellationToken) =>
                {
                    var result = await sender.Send(new UpdateStepCommand(processId, stepId, body.ToDraft(), body.Version), cancellationToken);
                    return result.ToHttpResult();
                })
            .WithName("updateStep")
            .WithTags("Processes")
            .Produces<StepResponse>()
            .RequireAuthorization();
}
