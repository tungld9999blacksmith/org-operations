namespace HRM.Platform.Infrastructure.Redis;

/// <summary>
/// All HRM Redis keys go through here so they share one prefix (easy to SCAN, delete in tests, separate per environment).
/// Example: <c>Cache("employee:42")</c> → <c>hrm:cache:employee:42</c>.
/// </summary>
public sealed class RedisKeys(string prefix = "hrm")
{
    public string Build(params string[] parts) =>
        string.Join(':', new[] { prefix }.Concat(parts.Select(p => p.Trim(':'))));

    public string Lock(string name) => Build("lock", name);

    public string Cache(string name) => Build("cache", name);

    public string RateLimit(string policy, string identity) => Build("ratelimit", policy, identity);

    public string Channel(string name) => Build("pubsub", name);

    public string Stream(string name) => Build("queue", name);
}
