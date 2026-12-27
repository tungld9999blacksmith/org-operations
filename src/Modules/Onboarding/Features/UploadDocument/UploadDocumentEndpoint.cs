using HRM.Onboarding.Common.Files;
using Microsoft.AspNetCore.Mvc;

namespace HRM.Onboarding.Features.UploadDocument;

internal sealed class UploadDocumentEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/portal/documents",
                async (IFormFile file, [FromForm] string docType, [FromForm] long? caseId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new UploadDocumentCommand(await UploadedFile.FromAsync(file, cancellationToken), docType, caseId), cancellationToken))
                        .ToHttpResult(d => Results.Created((string?)null, d)))
            .WithName("uploadDocument")
            .WithTags("Portal")
            .Produces<DocumentResponse>(StatusCodes.Status201Created)
            // The API uses bearer tokens, not cookies, so there is no cross-site request to protect against.
            .DisableAntiforgery()
            .RequireAuthorization();
}
