using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Bodies;
using HRM.Platform.Abstractions.Endpoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace HRM.Onboarding.Features.SetStepVariants;

internal sealed class SetStepVariantsEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPut("/onboarding/processes/{processId:long}/steps/{stepId:long}/variants",
                async (long processId, long stepId, VariantsWriteBody body, ISender sender, CancellationToken cancellationToken) =>
                {
                    var command = new SetStepVariantsCommand(processId, stepId, body.Kind, body.ToValues());
                    var result = await sender.Send(command, cancellationToken);
                    return result.ToHttpResult();
                })
            .WithName("setStepVariants")
            .WithTags("Processes")
            .Produces<StepResponse>()
            .RequireAuthorization();
}
