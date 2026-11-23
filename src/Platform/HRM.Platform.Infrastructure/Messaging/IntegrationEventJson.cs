using System.Text.Json;

namespace HRM.Platform.Infrastructure.Messaging;

/// <summary>Định dạng JSON của payload outbox. Ghi và đọc dùng cùng một cấu hình.</summary>
internal static class IntegrationEventJson
{
    public const int SchemaVersion = 1;

    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);
}
