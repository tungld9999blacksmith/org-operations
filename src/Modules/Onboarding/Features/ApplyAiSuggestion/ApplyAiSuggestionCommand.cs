namespace HRM.Onboarding.Features.ApplyAiSuggestion;

/// <summary>
/// HR accepts a suggestion: it is marked and filed under exported documents (BR-ONB-19). Nothing else changes.
/// Operation <c>applyAiSuggestion</c>.
/// </summary>
internal sealed record ApplyAiSuggestionCommand(long SuggestionId) : ICommand<AiSuggestionResponse>;
