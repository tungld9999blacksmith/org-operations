using System.Collections.Concurrent;
using System.Text.Json;
using HRM.Platform.Abstractions.Messaging;
using Microsoft.Extensions.Logging;
using StackExchange.Redis;

namespace HRM.Platform.Infrastructure.Redis;

/// <summary>
/// Hàng đợi trên Redis Streams (ADR-030). Consumer đọc lại message của chính nó chưa ACK trước,
/// rồi mới đọc message mới. Lỗi Redis được ném ra: hàng đợi không được âm thầm mất việc.
/// Message không đọc được JSON được ACK và bỏ qua kèm log, để không chặn cả hàng đợi.
/// </summary>
internal sealed partial class RedisStreamQueue(IConnectionMultiplexer redis, RedisKeys keys, ILogger<RedisStreamQueue> logger) : IMessageQueue
{
    private const string BodyField = "body";
    private const int MaxLength = 100_000;

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private readonly ConcurrentDictionary<string, byte> _groupsReady = new(StringComparer.Ordinal);

    public async Task<string> EnqueueAsync<T>(string queue, T message, CancellationToken cancellationToken = default)
    {
        var json = JsonSerializer.Serialize(message, Json);
        var id = await redis.GetDatabase().StreamAddAsync(
            keys.Stream(queue),
            BodyField,
            json,
            maxLength: MaxLength,
            useApproximateMaxLength: true);
        return id.ToString();
    }

    public async Task<IReadOnlyList<QueueMessage<T>>> ReadAsync<T>(
        string queue,
        string group,
        string consumer,
        int count = 10,
        CancellationToken cancellationToken = default)
    {
        var stream = keys.Stream(queue);
        await EnsureGroupAsync(stream, group);

        var db = redis.GetDatabase();

        // "0" trả về các message đã giao cho consumer này mà chưa ACK (sau khi khởi động lại); ">" là message mới.
        var entries = await db.StreamReadGroupAsync(stream, group, consumer, "0", count);
        if (entries.Length == 0)
        {
            entries = await db.StreamReadGroupAsync(stream, group, consumer, ">", count);
        }

        var result = new List<QueueMessage<T>>(entries.Length);
        foreach (var entry in entries)
        {
            var body = entry.Values.FirstOrDefault(v => v.Name == BodyField).Value;
            try
            {
                var value = JsonSerializer.Deserialize<T>(body.ToString(), Json);
                if (value is not null)
                {
                    result.Add(new QueueMessage<T>(entry.Id.ToString(), value));
                    continue;
                }
            }
            catch (JsonException)
            {
                // Rơi xuống nhánh bỏ qua bên dưới.
            }

            LogPoisonMessage(logger, queue, entry.Id.ToString());
            await db.StreamAcknowledgeAsync(stream, group, entry.Id);
        }

        return result;
    }

    public async Task AcknowledgeAsync(string queue, string group, string messageId, CancellationToken cancellationToken = default)
    {
        await redis.GetDatabase().StreamAcknowledgeAsync(keys.Stream(queue), group, messageId);
    }

    private async Task EnsureGroupAsync(RedisKey stream, string group)
    {
        var marker = $"{stream}|{group}";
        if (_groupsReady.ContainsKey(marker))
        {
            return;
        }

        try
        {
            await redis.GetDatabase().StreamCreateConsumerGroupAsync(stream, group, "0-0", createStream: true);
        }
        catch (RedisServerException ex) when (ex.Message.Contains("BUSYGROUP", StringComparison.Ordinal))
        {
            // Nhóm đã tồn tại: không sao.
        }

        _groupsReady.TryAdd(marker, 0);
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Hàng đợi {Queue}: message {MessageId} không đọc được JSON; đã ACK và bỏ qua")]
    private static partial void LogPoisonMessage(ILogger logger, string queue, string messageId);
}
