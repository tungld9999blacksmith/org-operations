namespace HRM.Onboarding.Features.UpdateDocumentFields;

internal sealed class UpdateDocumentFieldsEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapMethods("/portal/documents/{documentId:long}", ["PATCH"],
                async (long documentId, FieldsUpdateBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new UpdateDocumentFieldsCommand(documentId, body.Fields), cancellationToken)).ToHttpResult())
            .WithName("updateDocumentFields")
            .WithTags("Portal")
            .Produces<DocumentResponse>()
            .RequireAuthorization();
}
