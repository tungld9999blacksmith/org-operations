using HRM.Platform.AI.Llm;
using Microsoft.Extensions.AI;
using Microsoft.Extensions.Logging.Abstractions;

namespace HRM.UnitTests.Platform;

public sealed class FallbackChatClientTests
{
    [Fact]
    public async Task Uses_primary_when_it_succeeds()
    {
        var primary = new StubChatClient(_ => Task.FromResult("from the primary model"));
        var fallback = new StubChatClient(_ => Task.FromResult("from the fallback model"));
        var client = new FallbackChatClient(primary, fallback, TimeSpan.FromSeconds(5), NullLogger<FallbackChatClient>.Instance);

        var response = await client.GetResponseAsync([new ChatMessage(ChatRole.User, "hello")]);

        Assert.Equal("from the primary model", response.Text);
        Assert.Equal(0, fallback.Calls);
    }

    [Fact]
    public async Task Falls_back_when_primary_throws()
    {
        var primary = new StubChatClient(_ => Task.FromException<string>(new HttpRequestException("503")));
        var fallback = new StubChatClient(_ => Task.FromResult("from the fallback model"));
        var client = new FallbackChatClient(primary, fallback, TimeSpan.FromSeconds(5), NullLogger<FallbackChatClient>.Instance);

        var response = await client.GetResponseAsync([new ChatMessage(ChatRole.User, "hello")]);

        Assert.Equal("from the fallback model", response.Text);
        Assert.Equal(1, fallback.Calls);
    }

    [Fact]
    public async Task Falls_back_when_primary_exceeds_timeout()
    {
        var primary = new StubChatClient(async ct =>
        {
            await Task.Delay(Timeout.Infinite, ct);
            return "never reached";
        });
        var fallback = new StubChatClient(_ => Task.FromResult("from the fallback model"));
        var client = new FallbackChatClient(primary, fallback, TimeSpan.FromMilliseconds(50), NullLogger<FallbackChatClient>.Instance);

        var response = await client.GetResponseAsync([new ChatMessage(ChatRole.User, "hello")]);

        Assert.Equal("from the fallback model", response.Text);
    }

    [Fact]
    public async Task Caller_cancellation_does_not_trigger_fallback()
    {
        using var cts = new CancellationTokenSource();
        var primary = new StubChatClient(async ct =>
        {
            cts.Cancel();
            await Task.Delay(Timeout.Infinite, ct);
            return "x";
        });
        var fallback = new StubChatClient(_ => Task.FromResult("from the fallback model"));
        var client = new FallbackChatClient(primary, fallback, TimeSpan.FromSeconds(5), NullLogger<FallbackChatClient>.Instance);

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            client.GetResponseAsync([new ChatMessage(ChatRole.User, "hello")], cancellationToken: cts.Token));
        Assert.Equal(0, fallback.Calls);
    }

    private sealed class StubChatClient(Func<CancellationToken, Task<string>> reply) : IChatClient
    {
        public int Calls { get; private set; }

        public async Task<ChatResponse> GetResponseAsync(
            IEnumerable<ChatMessage> messages,
            ChatOptions? options = null,
            CancellationToken cancellationToken = default)
        {
            Calls++;
            var text = await reply(cancellationToken);
            return new ChatResponse(new ChatMessage(ChatRole.Assistant, text));
        }

        public IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(
            IEnumerable<ChatMessage> messages,
            ChatOptions? options = null,
            CancellationToken cancellationToken = default) =>
            throw new NotSupportedException();

        public object? GetService(Type serviceType, object? serviceKey = null) => null;

        public void Dispose()
        {
        }
    }
}
