namespace HRM.Onboarding.Features.ListReviewQueue;

internal sealed class ListReviewQueueEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/onboarding/review", async (ISender sender, CancellationToken cancellationToken, int page = 1, int pageSize = 20) =>
                (await sender.Send(new ListReviewQueueQuery(page, pageSize), cancellationToken)).ToHttpResult())
            .WithName("listReviewQueue")
            .WithTags("Document review")
            .Produces<ReviewQueuePageResponse>()
            .RequireAuthorization();
}
