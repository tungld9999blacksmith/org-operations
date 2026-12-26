using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Common.Bodies;
using HRM.Platform.Abstractions.Endpoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace HRM.Onboarding.Features.CreateProcess;

internal sealed class CreateProcessEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/processes",
                async (CreateProcessBody body, ISender sender, CancellationToken cancellationToken) =>
                {
                    var people = (body.People ?? []).Select(p => p.ToDraft()).ToList();
                    var command = new CreateProcessCommand(body.Type, body.Name, body.StartDate, people, body.TemplateId);
                    var result = await sender.Send(command, cancellationToken);
                    return result.ToHttpResult(detail => Results.Created($"/api/v1/onboarding/processes/{detail.Id}", detail));
                })
            .WithName("createProcess")
            .Produces<ProcessDetailResponse>(StatusCodes.Status201Created)
            .WithTags("Processes")
            .RequireAuthorization();
}
