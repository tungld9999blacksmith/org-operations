using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Responses;
using HRM.Platform.Abstractions.Endpoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace HRM.Onboarding.Features.ListTemplates;

internal sealed class ListTemplatesEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/onboarding/templates",
                async (int? page, int? pageSize, ISender sender, CancellationToken cancellationToken) =>
                {
                    var result = await sender.Send(new ListTemplatesQuery(page ?? 1, pageSize ?? 20), cancellationToken);
                    return result.ToHttpResult();
                })
            .WithName("listTemplates")
            .Produces<TemplatePageResponse>()
            .WithTags("Templates")
            .RequireAuthorization();
}
