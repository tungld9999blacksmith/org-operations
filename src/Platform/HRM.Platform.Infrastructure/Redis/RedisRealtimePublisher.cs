using System.Text.Json;
using HRM.Platform.Abstractions.Messaging;
using HRM.Platform.Infrastructure.Observability;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace HRM.Platform.Infrastructure.Redis;

/// <summary>
/// Pub/sub đẩy realtime (ADR-030). Không đảm bảo giao nhận: lỗi Redis chỉ ghi log, client đang offline
/// đồng bộ lại qua REST. Không dùng cho việc phải chắc chắn xảy ra (việc đó đi qua outbox).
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

    [LoggerMessage(Level = LogLevel.Warning, Message = "Realtime kênh {Channel} không gửi được ({ErrorType}); client sẽ tải lại qua REST")]
    private static partial void LogDropped(ILogger logger, string channel, string errorType);
}
