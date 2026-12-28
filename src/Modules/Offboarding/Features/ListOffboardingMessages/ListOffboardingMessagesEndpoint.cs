namespace HRM.Offboarding.Features.ListOffboardingMessages;

internal sealed class ListOffboardingMessagesEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapGet("/offboarding/cases/{caseId:long}/messages",
                async (long caseId, string? channel, int? page, int? pageSize, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new ListOffboardingMessagesQuery(caseId, channel, page ?? 1, pageSize ?? 20), cancellationToken)).ToHttpResult())
            .WithName("listOffboardingMessages")
            .WithTags("Tracking")
            .Produces<CaseMessagePageResponse>()
            .RequireAuthorization();
}
