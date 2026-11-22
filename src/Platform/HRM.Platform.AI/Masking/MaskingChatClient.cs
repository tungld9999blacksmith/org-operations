using HRM.Platform.Abstractions.AI;
using Microsoft.Extensions.AI;

namespace HRM.Platform.AI.Masking;

/// <summary>
/// Middleware IChatClient ngoài cùng: che dữ liệu nhạy cảm trong tin nhắn trước khi tới cache, log, telemetry và model.
/// Không che được → ném lỗi, không gửi (NFR-AI-02).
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
                    ?? throw new InvalidOperationException("AI_MASKING_BLOCKED: nội dung có dữ liệu không che được.")))
            .ToList();
}
