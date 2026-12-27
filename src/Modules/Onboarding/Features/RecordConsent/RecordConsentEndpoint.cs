namespace HRM.Onboarding.Features.RecordConsent;

internal sealed class RecordConsentEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/portal/consent", async (ConsentBody body, ISender sender, CancellationToken cancellationToken) =>
                (await sender.Send(new RecordConsentCommand(body.PolicyVersion, body.Agreed), cancellationToken))
                    .ToHttpResult(consent => Results.Created((string?)null, consent)))
            .WithName("recordConsent")
            .WithTags("Portal")
            .Produces<ConsentResponse>(StatusCodes.Status201Created)
            .RequireAuthorization();
}
