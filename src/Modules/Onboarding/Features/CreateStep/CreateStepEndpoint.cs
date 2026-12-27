using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Bodies;
using HRM.Platform.Abstractions.Endpoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace HRM.Onboarding.Features.CreateStep;

internal sealed class CreateStepEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/processes/{processId:long}/steps",
                async (long processId, StepWriteBody body, ISender sender, CancellationToken cancellationToken) =>
                {
                    var result = await sender.Send(new CreateStepCommand(processId, body.ToDraft()), cancellationToken);
                    return result.ToHttpResult(step => Results.Created(
                        $"/api/v1/onboarding/processes/{processId}/steps/{step.Id}", step));
                })
            .WithName("createStep")
            .WithTags("Processes")
            .Produces<StepResponse>(StatusCodes.Status201Created)
            .RequireAuthorization();
}
