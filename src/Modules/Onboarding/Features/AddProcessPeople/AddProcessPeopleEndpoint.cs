using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Bodies;
using HRM.Platform.Abstractions.Endpoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace HRM.Onboarding.Features.AddProcessPeople;

internal sealed class AddProcessPeopleEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/processes/{processId:long}/people",
                async (long processId, PeopleAddBody body, ISender sender, CancellationToken cancellationToken) =>
                {
                    var people = body.People.Select(p => p.ToDraft()).ToList();
                    var result = await sender.Send(new AddProcessPeopleCommand(processId, people), cancellationToken);
                    return result.ToHttpResult();
                })
            .WithName("addProcessPeople")
            .WithTags("Processes")
            .Produces<PeopleImportResponse>()
            .RequireAuthorization();
}
