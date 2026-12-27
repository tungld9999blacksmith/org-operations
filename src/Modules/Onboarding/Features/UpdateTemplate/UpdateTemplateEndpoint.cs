using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Common.Bodies;
using HRM.Platform.Abstractions.Endpoints;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace HRM.Onboarding.Features.UpdateTemplate;

internal sealed class UpdateTemplateEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPut("/onboarding/templates/{templateId:long}",
                async (long templateId, TemplateWriteBody body, ISender sender, CancellationToken cancellationToken) =>
                {
                    var result = await sender.Send(new UpdateTemplateCommand(templateId, body.ToDraft()), cancellationToken);
                    return result.ToHttpResult();
                })
            .WithName("updateTemplate")
            .Produces<TemplateResponse>()
            .WithTags("Templates")
            .RequireAuthorization();
}
