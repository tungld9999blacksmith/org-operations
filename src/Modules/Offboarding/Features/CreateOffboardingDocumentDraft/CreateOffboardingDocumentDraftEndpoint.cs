namespace HRM.Offboarding.Features.CreateOffboardingDocumentDraft;

internal sealed class CreateOffboardingDocumentDraftEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/leavers/{leaverId:long}/documents/drafts",
                async (long leaverId, DocumentDraftBody body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new CreateOffboardingDocumentDraftCommand(leaverId, body), cancellationToken))
                        .ToHttpResult(created => Results.Created((string?)null, created)))
            .WithName("createOffboardingDocumentDraft")
            .WithTags("Clearance & Settlement")
            .Produces<OffboardingDocumentResponse>(StatusCodes.Status201Created)
            .RequireAuthorization();
}
