namespace HRM.Onboarding.Features.ListLibraryItems;

internal sealed class ListLibraryItemsEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app)
    {
        app.MapGet("/onboarding/processes/{processId:long}/library",
                async (long processId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new ListLibraryItemsQuery(processId, ExportsOnly: false), cancellationToken)).ToHttpResult())
            .WithName("listLibraryItems")
            .WithTags("Library")
            .Produces<LibraryListResponse>()
            .RequireAuthorization();

        app.MapGet("/onboarding/processes/{processId:long}/exports",
                async (long processId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new ListLibraryItemsQuery(processId, ExportsOnly: true), cancellationToken)).ToHttpResult())
            .WithName("listExportedDocuments")
            .WithTags("Library")
            .Produces<LibraryListResponse>()
            .RequireAuthorization();
    }
}
