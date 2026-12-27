using HRM.Platform.Abstractions.AI;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace HRM.Platform.AI.Llm;

/// <summary>ITextGenerator on the registered IChatClient (masking, cache and telemetry are in its pipeline).</summary>
internal sealed partial class ChatClientTextGenerator(IServiceProvider services, ILogger<ChatClientTextGenerator> logger) : ITextGenerator
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(20);

    /// <summary>Null when Ai:Enabled = false.</summary>
    private readonly IChatClient? _client = services.GetService<IChatClient>();

    public bool IsEnabled => _client is not null;

    public async Task<GeneratedText?> GenerateAsync(string systemPrompt, string userPrompt, CancellationToken cancellationToken = default)
    {
        if (_client is null)
        {
            return null;
        }

        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        timeout.CancelAfter(Timeout);
        try
        {
            var response = await _client.GetResponseAsync(
                [new ChatMessage(ChatRole.System, systemPrompt), new ChatMessage(ChatRole.User, userPrompt)],
                cancellationToken: timeout.Token);
            return string.IsNullOrWhiteSpace(response.Text) ? null : new GeneratedText(response.Text.Trim(), response.ModelId);
        }
        catch (Exception ex) when (!cancellationToken.IsCancellationRequested)
        {
            // The message may quote the prompt: log only the exception type.
            LogFailed(logger, ex.GetType().Name);
            return null;
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "AI text generation failed ({ErrorType})")]
    private static partial void LogFailed(ILogger logger, string errorType);
}
