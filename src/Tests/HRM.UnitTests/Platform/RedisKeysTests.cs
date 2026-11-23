using HRM.Platform.Infrastructure.Redis;

namespace HRM.UnitTests.Platform;

public sealed class RedisKeysTests
{
    [Fact]
    public void Keys_share_the_prefix_and_namespace_per_kind()
    {
        var keys = new RedisKeys();

        Assert.Equal("hrm:cache:employee:42", keys.Cache("employee:42"));
        Assert.Equal("hrm:lock:reminder-job", keys.Lock("reminder-job"));
        Assert.Equal("hrm:ratelimit:login:alice", keys.RateLimit("login", "alice"));
        Assert.Equal("hrm:pubsub:tickets", keys.Channel("tickets"));
        Assert.Equal("hrm:queue:mail", keys.Stream("mail"));
    }

    [Fact]
    public void Build_trims_stray_separators_from_parts()
    {
        var keys = new RedisKeys("app");

        Assert.Equal("app:cache:a:b", keys.Build(":cache:", "a:", ":b"));
    }
}
