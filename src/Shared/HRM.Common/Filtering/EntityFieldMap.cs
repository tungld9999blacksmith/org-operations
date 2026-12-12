using System.Reflection;

namespace HRM.Common.Filtering;

/// <summary>A field that filters, sorting, keyset pagination and updates may reference.</summary>
/// <param name="Name">Canonical CLR property name, for example <c>CreatedAt</c>.</param>
/// <param name="IsNullable">The column accepts <c>null</c>; such a field cannot be a keyset / cursor sort key.</param>
public sealed record EntityField(string Name, Type ClrType, bool IsNullable, bool IsKey);

/// <summary>
/// Whitelist of the fields of one entity that callers may reference by name. Lookups are case-insensitive and
/// return the canonical field, so request parameters (<c>createdAt</c>) can be passed through safely.
/// </summary>
public interface IEntityFieldMap
{
    string EntityName { get; }

    /// <summary>Primary-key fields, in key order. Always appended to a sort order as the tie-breaker.</summary>
    IReadOnlyList<EntityField> KeyFields { get; }

    bool TryGetField(string name, out EntityField field);
}

public static class EntityFieldMapExtensions
{
    /// <summary>The canonical field, or <see cref="Errors.UnknownFieldException"/>.</summary>
    public static EntityField GetField(this IEntityFieldMap map, string name) =>
        map.TryGetField(name, out var field)
            ? field
            : throw new Errors.UnknownFieldException(map.EntityName, name);
}

/// <summary>
/// Field map built by reflection: every public instance property of a scalar type (numbers, text, bool, enums,
/// <see cref="Guid"/>, dates and times, and their nullable forms). Used when no persistence metadata exists,
/// for example by in-memory repositories in tests.
/// </summary>
public sealed class ReflectionEntityFieldMap<TEntity> : IEntityFieldMap
{
    private static readonly NullabilityInfoContext Nullability = new();
    private readonly Dictionary<string, EntityField> _fields;

    /// <param name="keyFields">Primary-key property names. Defaults to <c>Id</c>.</param>
    public ReflectionEntityFieldMap(params string[] keyFields)
    {
        if (keyFields.Length == 0)
        {
            keyFields = ["Id"];
        }

        var keys = new HashSet<string>(keyFields, StringComparer.OrdinalIgnoreCase);
        _fields = new Dictionary<string, EntityField>(StringComparer.OrdinalIgnoreCase);

        foreach (var property in typeof(TEntity).GetProperties(BindingFlags.Public | BindingFlags.Instance))
        {
            if (!property.CanRead || property.GetIndexParameters().Length > 0 || !ValueConversion.IsScalar(property.PropertyType))
            {
                continue;
            }

            var nullable = Nullable.GetUnderlyingType(property.PropertyType) is not null
                || (!property.PropertyType.IsValueType
                    && Nullability.Create(property).ReadState != NullabilityState.NotNull);

            _fields.TryAdd(property.Name, new EntityField(property.Name, property.PropertyType, nullable, keys.Contains(property.Name)));
        }

        KeyFields = keyFields
            .Select(k => _fields.TryGetValue(k, out var f)
                ? f
                : throw new ArgumentException($"{typeof(TEntity).Name} has no scalar property '{k}' to use as key.", nameof(keyFields)))
            .ToList();
    }

    public string EntityName => typeof(TEntity).Name;

    public IReadOnlyList<EntityField> KeyFields { get; }

    public bool TryGetField(string name, out EntityField field) => _fields.TryGetValue(name, out field!);
}
