using Microsoft.AspNetCore.Mvc;

namespace HRM.Offboarding.Features.RecordDocumentSigned;

internal sealed class RecordDocumentSignedEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/documents/{documentId:long}/signed",
                async (long documentId, IFormFile? file, [FromForm] DateOnly? signedAt, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new RecordDocumentSignedCommand(
                        documentId, file is null ? null : await UploadedFile.FromAsync(file, cancellationToken), signedAt), cancellationToken))
                        .ToHttpResult())
            .WithName("recordDocumentSigned")
            .WithTags("Clearance & Settlement")
            .Produces<OffboardingDocumentResponse>()
            .DisableAntiforgery()
            .RequireAuthorization();
}
