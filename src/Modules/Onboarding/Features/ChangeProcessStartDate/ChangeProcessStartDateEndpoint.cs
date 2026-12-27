using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Bodies;
using HRM.Platform.Abstractions.Endpoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace HRM.Onboarding.Features.ChangeProcessStartDate;

internal sealed class ChangeProcessStartDateEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/processes/{processId:long}/start-date",
                async (long processId, StartDateChangeBody body, ISender sender, CancellationToken cancellationToken) =>
                {
                    var command = new ChangeProcessStartDateCommand(processId, body.StartDate, body.Version);
                    var result = await sender.Send(command, cancellationToken);
                    return result.ToHttpResult();
                })
            .WithName("changeProcessStartDate")
            .WithTags("Processes")
            .Produces<StartDateChangeResponse>()
            .RequireAuthorization();
}
