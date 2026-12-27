namespace HRM.Onboarding.Features.RequestDocumentSupplement;

internal sealed class RequestDocumentSupplementEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/documents/{documentId:long}/supplement",
                async (long documentId, ReasonBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new RequestDocumentSupplementCommand(documentId, body.Reason), cancellationToken)).ToHttpResult())
            .WithName("requestDocumentSupplement")
            .WithTags("Document review")
            .Produces<DocumentResponse>()
            .RequireAuthorization();
}
