namespace HRM.Platform.Infrastructure.Redis;

/// <summary>
/// Mọi khoá Redis của HRM đi qua đây để có chung tiền tố (dễ SCAN, xoá khi test, tách theo môi trường).
/// Ví dụ: <c>Cache("employee:42")</c> → <c>hrm:cache:employee:42</c>.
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
