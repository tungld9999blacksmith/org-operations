using System.Reflection;

namespace HRM.Platform.Persistence;

/// <summary>List of module assemblies with EF Core configuration. Each Add&lt;Module&gt;Module() registers its own assembly.</summary>
public sealed class ModelAssemblyRegistry
{
    private readonly HashSet<Assembly> _assemblies = [];

    public IReadOnlyCollection<Assembly> Assemblies => _assemblies;

    public void Add(Assembly assembly) => _assemblies.Add(assembly);
}
