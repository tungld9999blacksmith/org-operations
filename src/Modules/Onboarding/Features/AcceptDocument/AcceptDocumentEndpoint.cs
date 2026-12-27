namespace HRM.Onboarding.Features.AcceptDocument;

internal sealed class AcceptDocumentEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/documents/{documentId:long}/accept",
                async (long documentId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new AcceptDocumentCommand(documentId), cancellationToken)).ToHttpResult())
            .WithName("acceptDocument")
            .WithTags("Document review")
            .Produces<DocumentResponse>()
            .RequireAuthorization();
}
