namespace HRM.Onboarding.Features.GetDocumentReview;

internal sealed class GetDocumentReviewEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/onboarding/review/{caseId:long}", async (long caseId, ISender sender, CancellationToken cancellationToken) =>
                (await sender.Send(new GetDocumentReviewQuery(caseId), cancellationToken)).ToHttpResult())
            .WithName("getDocumentReview")
            .WithTags("Document review")
            .Produces<DocumentReviewResponse>()
            .RequireAuthorization();
}
