using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Bodies;
using HRM.Platform.Abstractions.Endpoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace HRM.Onboarding.Features.CreatePrepTask;

internal sealed class CreatePrepTaskEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/processes/{processId:long}/prep-tasks",
                async (long processId, PrepTaskWriteBody body, ISender sender, CancellationToken cancellationToken) =>
                {
                    var result = await sender.Send(new CreatePrepTaskCommand(processId, body.ToDraft()), cancellationToken);
                    return result.ToHttpResult(task => Results.Created(
                        $"/api/v1/onboarding/processes/{processId}/prep-tasks/{task.Id}", task));
                })
            .WithName("createPrepTask")
            .WithTags("Processes")
            .Produces<PrepTaskResponse>(StatusCodes.Status201Created)
            .RequireAuthorization();
}
