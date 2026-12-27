using System.Text.Json.Serialization;

namespace HRM.Onboarding.Features.RequestAiSuggestion;

/// <summary>Asks AI for a text. The result is only a suggestion until HR applies it. Operation <c>requestAiSuggestion</c>.</summary>
internal sealed record RequestAiSuggestionCommand(string Feature, string TargetRef, string? Prompt) : ICommand<AiSuggestionResponse>;

internal sealed record AiSuggestionBody([property: JsonRequired] string Feature, [property: JsonRequired] string TargetRef, string? Prompt);
