using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging;

namespace HRM.Platform.AI.Llm;

/// <summary>
/// Thử model chính; nếu lỗi hoặc quá <c>Timeout</c> thì gọi model dự phòng (ADR-019, NFR-AI-05).
/// Chỉ áp dụng cho lời gọi không streaming: khi streaming, nửa câu đã phát ra không thể thu hồi,
/// nên streaming đi thẳng tới model chính. Hủy từ phía người gọi không kích hoạt dự phòng.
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
            // Chỉ ghi tên lớp lỗi: thông báo lỗi của model có thể lặp lại nội dung prompt.
            LogFallback(logger, ex.GetType().Name);
            return await fallback.GetResponseAsync(conversation, options, cancellationToken);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Model chính lỗi ({ErrorType}); chuyển sang model dự phòng")]
    private static partial void LogFallback(ILogger<FallbackChatClient> logger, string errorType);
}
