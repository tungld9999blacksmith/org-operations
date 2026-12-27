namespace HRM.Onboarding.Features.ConfirmDocumentField;

internal sealed class ConfirmDocumentFieldEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/onboarding/documents/{documentId:long}/fields/{fieldId:long}/confirm",
                async (long documentId, long fieldId, FieldConfirmBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new ConfirmDocumentFieldCommand(documentId, fieldId, body.FinalValue, body.Resolution), cancellationToken))
                        .ToHttpResult())
            .WithName("confirmDocumentField")
            .WithTags("Document review")
            .Produces<DocumentFieldResponse>()
            .RequireAuthorization();
}
