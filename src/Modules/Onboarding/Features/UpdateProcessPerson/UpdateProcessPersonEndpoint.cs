using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Bodies;
using HRM.Onboarding.Domain;
using HRM.Platform.Abstractions.Endpoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace HRM.Onboarding.Features.UpdateProcessPerson;

internal sealed class UpdateProcessPersonEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapMethods("/onboarding/processes/{processId:long}/people/{personId:long}", ["PATCH"],
                async (long processId, long personId, PersonUpdateBody body, ISender sender, CancellationToken cancellationToken) =>
                {
                    var command = new UpdateProcessPersonCommand(processId, personId, body.ToPatch());
                    var result = await sender.Send(command, cancellationToken);
                    return result.ToHttpResult();
                })
            .WithName("updateProcessPerson")
            .WithTags("Processes")
            .Produces<ProcessPersonResponse>()
            .RequireAuthorization();
}
