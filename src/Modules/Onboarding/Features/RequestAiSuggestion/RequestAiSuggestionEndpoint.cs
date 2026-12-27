namespace HRM.Onboarding.Features.RequestAiSuggestion;

internal sealed class RequestAiSuggestionEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/ai/suggestions", async (AiSuggestionBody body, ISender sender, CancellationToken cancellationToken) =>
                (await sender.Send(new RequestAiSuggestionCommand(body.Feature, body.TargetRef, body.Prompt), cancellationToken))
                    .ToHttpResult(suggestion => Results.Created((string?)null, suggestion)))
            .WithName("requestAiSuggestion")
            .WithTags("AI")
            .Produces<AiSuggestionResponse>(StatusCodes.Status201Created)
            .RequireAuthorization();
}
