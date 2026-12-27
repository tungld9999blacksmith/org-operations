namespace HRM.Platform.Abstractions.AI;

/// <summary>
/// One-shot text generation for module features. Input is masked before it reaches the model (NFR-AI-02).
/// When AI is off, <see cref="IsEnabled"/> is false and callers fall back to their non-AI path (NFR-AI-05).
/// </summary>
public interface ITextGenerator
{
    bool IsEnabled { get; }

    /// <returns><c>null</c> when the model fails, times out, or the text cannot be masked safely.</returns>
    Task<GeneratedText?> GenerateAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default);
}

public sealed record GeneratedText(string Text, string? Model);
