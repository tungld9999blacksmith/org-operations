using System.Collections.Concurrent;
using HRM.Common.Filtering;
using Microsoft.EntityFrameworkCore.Metadata;

namespace HRM.Platform.Persistence.Repositories;

/// <summary>
/// <see cref="IEntityFieldMap"/> from the EF Core model: every mapped scalar property that has a CLR property
/// (shadow and field-only properties are not exposed). Nullability and the primary key come from the model,
/// so they match the database columns.
/// </summary>
public sealed class EfEntityFieldMap : IEntityFieldMap
{
    private static readonly ConcurrentDictionary<(IModel Model, Type Type), EfEntityFieldMap> Cache = new();
    private readonly Dictionary<string, EntityField> _fields;

    private EfEntityFieldMap(IEntityType entityType)
    {
        EntityName = entityType.ClrType.Name;
        var keyNames = entityType.FindPrimaryKey()?.Properties.Select(p => p.Name).ToHashSet() ?? [];

        _fields = entityType.GetProperties()
            .Where(p => p.PropertyInfo is not null && ValueConversion.IsScalar(p.ClrType))
            .ToDictionary(
                p => p.Name,
                p => new EntityField(p.Name, p.ClrType, p.IsNullable, keyNames.Contains(p.Name)),
                StringComparer.OrdinalIgnoreCase);

        KeyFields = (entityType.FindPrimaryKey()?.Properties ?? [])
            .Select(p => _fields.TryGetValue(p.Name, out var f)
                ? f
                : throw new InvalidOperationException(
                    $"Primary key '{p.Name}' of {EntityName} has no CLR property; generic repositories need one."))
            .ToList();

        if (KeyFields.Count == 0)
        {
            throw new InvalidOperationException($"{EntityName} is keyless; generic repositories need a primary key.");
        }
    }

    public string EntityName { get; }

    public IReadOnlyList<EntityField> KeyFields { get; }

    public static EfEntityFieldMap For<TEntity>(IModel model) =>
        Cache.GetOrAdd((model, typeof(TEntity)), static key =>
            new EfEntityFieldMap(key.Model.FindEntityType(key.Type)
                ?? throw new InvalidOperationException($"{key.Type.Name} is not mapped in the EF Core model.")));

    public bool TryGetField(string name, out EntityField field) => _fields.TryGetValue(name, out field!);
}
