namespace HRM.Onboarding.Common.Responses;

internal sealed record AiSuggestionResponse(long Id, SuggestionStatus Status, string Label, string Output, string? Model)
{
    public static AiSuggestionResponse From(AiSuggestion suggestion) =>
        new(suggestion.Id, suggestion.Status, AiSuggestion.LabelText, suggestion.Output, suggestion.Model);
}
