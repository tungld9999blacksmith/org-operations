namespace HRM.Onboarding.Features.GetLibraryFile;

internal sealed class GetLibraryFileEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/onboarding/processes/{processId:long}/library/{itemId:long}/file",
                async (long processId, long itemId, HttpContext http, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new GetLibraryFileQuery(processId, itemId), cancellationToken))
                        .ToHttpResult(f => f.ToHttpResult(http, download: true)))
            .WithName("getLibraryFile")
            .WithTags("Library")
            .Produces(StatusCodes.Status200OK, contentType: "application/octet-stream")
            .RequireAuthorization();
}
