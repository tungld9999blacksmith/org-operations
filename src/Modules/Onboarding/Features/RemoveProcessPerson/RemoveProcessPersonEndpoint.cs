using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Bodies;
using HRM.Platform.Abstractions.Endpoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace HRM.Onboarding.Features.RemoveProcessPerson;

internal sealed class RemoveProcessPersonEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/processes/{processId:long}/people/{personId:long}/remove",
                async (long processId, long personId, ReasonBody body, ISender sender, CancellationToken cancellationToken) =>
                {
                    var result = await sender.Send(new RemoveProcessPersonCommand(processId, personId, body.Reason), cancellationToken);
                    return result.ToHttpResult();
                })
            .WithName("removeProcessPerson")
            .WithTags("Processes")
            .Produces<ProcessPersonResponse>()
            .RequireAuthorization();
}
