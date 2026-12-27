using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Bodies;
using HRM.Platform.Abstractions.Endpoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace HRM.Onboarding.Features.UpdatePrepTask;

internal sealed class UpdatePrepTaskEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapMethods("/onboarding/prep-tasks/{prepTaskId:long}", ["PATCH"],
                async (long prepTaskId, PrepTaskUpdateBody body, ISender sender, CancellationToken cancellationToken) =>
                {
                    var result = await sender.Send(new UpdatePrepTaskCommand(prepTaskId, body.ToPatch()), cancellationToken);
                    return result.ToHttpResult();
                })
            .WithName("updatePrepTask")
            .WithTags("Processes")
            .Produces<PrepTaskResponse>()
            .RequireAuthorization();
}
