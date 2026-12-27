namespace HRM.Onboarding.Features.SubmitDocuments;

internal sealed class SubmitDocumentsEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/portal/documents/submit", async (DocumentsSubmitBody body, ISender sender, CancellationToken cancellationToken) =>
                (await sender.Send(new SubmitDocumentsCommand(body.Deferred ?? []), cancellationToken)).ToHttpResult())
            .WithName("submitDocuments")
            .WithTags("Portal")
            .Produces<PortalHomeResponse>()
            .RequireAuthorization();
}
