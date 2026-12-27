using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Common.Bodies;
using HRM.Platform.Abstractions.Endpoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace HRM.Onboarding.Features.CreateTemplate;

internal sealed class CreateTemplateEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/templates",
                async (TemplateWriteBody body, ISender sender, CancellationToken cancellationToken) =>
                {
                    var result = await sender.Send(new CreateTemplateCommand(body.ToDraft()), cancellationToken);
                    return result.ToHttpResult(t => Results.Created($"/api/v1/onboarding/templates/{t.Id}", t));
                })
            .WithName("createTemplate")
            .Produces<TemplateResponse>(StatusCodes.Status201Created)
            .WithTags("Templates")
            .RequireAuthorization();
}
