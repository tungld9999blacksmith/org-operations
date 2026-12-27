using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace HRM.Platform.AI.Llm;

/// <summary>
/// Tries the primary model; if it fails or exceeds <c>Timeout</c>, calls the fallback model (ADR-019, NFR-AI-05).
/// Applies only to non-streaming calls: when streaming, a partial answer already sent cannot be recalled,
/// so streaming goes straight to the primary model. Cancellation by the caller does not trigger the fallback.
/// </summary>
internal sealed partial class FallbackChatClient(
    IChatClient primary,
    IChatClient fallback,
    TimeSpan timeout,
    ILogger<FallbackChatClient> logger) : DelegatingChatClient(primary)
{
    public override async Task<ChatResponse> GetResponseAsync(
        IEnumerable<ChatMessage> messages,
        ChatOptions? options = null,
        CancellationToken cancellationToken = default)
    {
        var conversation = messages.ToList();
        try
        {
            using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            timeoutCts.CancelAfter(timeout);
            return await InnerClient.GetResponseAsync(conversation, options, timeoutCts.Token);
        }
        catch (Exception ex) when (ex is not OperationCanceledException || !cancellationToken.IsCancellationRequested)
        {
            // Log only the exception type name: a model error message may repeat the prompt content.
            LogFallback(logger, ex.GetType().Name);
            return await fallback.GetResponseAsync(conversation, options, cancellationToken);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Primary model failed ({ErrorType}); switching to the fallback model")]
    private static partial void LogFallback(ILogger<FallbackChatClient> logger, string errorType);
}
