using System.Text.Json;
using HRM.Platform.Abstractions.Messaging;
using HRM.Platform.Infrastructure.Observability;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace HRM.Platform.Infrastructure.Redis;

/// <summary>
/// Pub/sub pushes realtime updates (ADR-030). Delivery is not guaranteed: a Redis error is only logged, and offline clients
/// resync over REST. Do not use it for work that must happen for sure (that goes through the outbox).
/// </summary>
internal sealed partial class RedisRealtimePublisher(IConnectionMultiplexer redis, RedisKeys keys, ILogger<RedisRealtimePublisher> logger) : IRealtimePublisher
{
    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    public async Task PublishAsync<T>(string channel, T message, CancellationToken cancellationToken = default)
    {
        try
        {
            var json = JsonSerializer.Serialize(message, Json);
            await redis.GetSubscriber().PublishAsync(RedisChannel.Literal(keys.Channel(channel)), json);
        }
        catch (RedisException ex)
        {
            HrmTelemetry.CacheErrors.Add(1);
            LogDropped(logger, channel, ex.GetType().Name);
        }
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "Realtime channel {Channel} could not be sent ({ErrorType}); the client will reload through REST")]
    private static partial void LogDropped(ILogger logger, string channel, string errorType);
}
