namespace HRM.Onboarding.Features.GetDocumentFile;

internal sealed class GetDocumentFileEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/onboarding/documents/{documentId:long}/file",
                async (long documentId, HttpContext http, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new GetDocumentFileQuery(documentId), cancellationToken)).ToHttpResult(f => f.ToHttpResult(http, download: false)))
            .WithName("getDocumentFile")
            .WithTags("Document review")
            .Produces(StatusCodes.Status200OK, contentType: "application/octet-stream")
            .RequireAuthorization();
}
