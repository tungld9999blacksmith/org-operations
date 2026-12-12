using System.Text.Json;

namespace HRM.Platform.Infrastructure.Messaging;

/// <summary>JSON format of the outbox payload. Writing and reading use the same configuration.</summary>
internal static class IntegrationEventJson
{
    public const int SchemaVersion = 1;

    public static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);
}
