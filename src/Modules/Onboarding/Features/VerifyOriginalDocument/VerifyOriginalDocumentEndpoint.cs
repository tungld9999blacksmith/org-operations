namespace HRM.Onboarding.Features.VerifyOriginalDocument;

internal sealed class VerifyOriginalDocumentEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/documents/{documentId:long}/verify-original",
                async (long documentId, OriginalVerifyBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new VerifyOriginalDocumentCommand(documentId, body.OriginalReturned, body.Differences), cancellationToken))
                        .ToHttpResult())
            .WithName("verifyOriginalDocument")
            .WithTags("Document review")
            .Produces<DocumentResponse>()
            .RequireAuthorization();
}
