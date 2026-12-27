using HRM.Platform.Abstractions.AI;
using Microsoft.Extensions.AI;

namespace HRM.Platform.AI.Masking;

/// <summary>
/// Outermost IChatClient middleware: masks sensitive data in messages before they reach the cache, logs, telemetry and the model.
/// If masking fails → throw, do not send (NFR-AI-02).
/// </summary>
internal sealed class MaskingChatClient(IChatClient innerClient, IDataMasker masker) : DelegatingChatClient(innerClient)
{
    public override Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        base.GetResponseAsync(Mask(messages), options, cancellationToken);

    public override IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
        IEnumerable<ChatMessage> messages, ChatOptions? options = null, CancellationToken cancellationToken = default) =>
        base.GetStreamingResponseAsync(Mask(messages), options, cancellationToken);

    private List<ChatMessage> Mask(IEnumerable<ChatMessage> messages) =>
        messages.Select(m => string.IsNullOrEmpty(m.Text)
                ? m
                : new ChatMessage(m.Role, masker.Mask(m.Text)
                    ?? throw new InvalidOperationException("AI_MASKING_BLOCKED: the content contains data that cannot be masked.")))
            .ToList();
}
