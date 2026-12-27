namespace HRM.Onboarding.Features.ApplyAiSuggestion;

internal sealed class ApplyAiSuggestionEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/ai/suggestions/{suggestionId:long}/apply",
                async (long suggestionId, ISender sender, CancellationToken cancellationToken) =>
                    (await sender.Send(new ApplyAiSuggestionCommand(suggestionId), cancellationToken)).ToHttpResult())
            .WithName("applyAiSuggestion")
            .WithTags("AI")
            .Produces<AiSuggestionResponse>()
            .RequireAuthorization();
}
