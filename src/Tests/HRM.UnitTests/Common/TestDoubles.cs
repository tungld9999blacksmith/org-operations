using System.Reflection;
using HRM.SharedKernel;

namespace HRM.UnitTests.Common;

internal static class TestDoubles
{
    /// <summary>The database assigns IDs; tests that link entities set them.</summary>
    public static T WithId<T>(this T entity, long id) where T : Entity
    {
        typeof(Entity).GetProperty(nameof(Entity.Id))!.SetValue(entity, id);
        return entity;
    }

    /// <summary>Implements only the named methods of an interface; any other call fails the test.</summary>
    public static T Stub<T>(params (string Method, Func<object?[], object?> Reply)[] replies) where T : class
    {
        var stub = DispatchProxy.Create<T, StubProxy>();
        ((StubProxy)(object)stub).Replies = replies.ToDictionary(r => r.Method, r => r.Reply);
        return stub;
    }

    public class StubProxy : DispatchProxy
    {
        internal Dictionary<string, Func<object?[], object?>> Replies { get; set; } = [];

        protected override object? Invoke(MethodInfo? targetMethod, object?[]? args) =>
            Replies.TryGetValue(targetMethod!.Name, out var reply)
                ? reply(args ?? [])
                : throw new InvalidOperationException($"Unexpected call: {targetMethod.Name}");
    }
}
