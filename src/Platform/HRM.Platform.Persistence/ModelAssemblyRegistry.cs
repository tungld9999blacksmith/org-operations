using System.Reflection;

namespace HRM.Platform.Persistence;

/// <summary>Danh sách assembly module có cấu hình EF Core. Mỗi Add&lt;Module&gt;Module() đăng ký assembly của mình.</summary>
public sealed class ModelAssemblyRegistry
{
    private readonly HashSet<Assembly> _assemblies = [];

    public IReadOnlyCollection<Assembly> Assemblies => _assemblies;

    public void Add(Assembly assembly) => _assemblies.Add(assembly);
}
