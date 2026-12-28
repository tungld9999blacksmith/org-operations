namespace HRM.Offboarding.Features.IssueOffboardingDocument;

internal sealed class IssueOffboardingDocumentEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/offboarding/documents/{documentId:long}/issue",
                async (long documentId, DocumentIssueBody? body, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new IssueOffboardingDocumentCommand(documentId, body ?? new DocumentIssueBody(null, null)), cancellationToken)).ToHttpResult())
            .WithName("issueOffboardingDocument")
            .WithTags("Clearance & Settlement")
            .Produces<OffboardingDocumentResponse>()
            .RequireAuthorization();
}
