namespace HRM.Common.Errors;

/// <summary>Base class for every error raised by the generic data-access layer.</summary>
public class DataAccessException : Exception
{
    public DataAccessException(string message, Exception? inner = null) : base(message, inner)
    {
    }
}

/// <summary>No entity of <see cref="EntityName"/> has the requested id.</summary>
public sealed class EntityNotFoundException(string entityName, object? entityId)
    : DataAccessException($"{entityName} with id={entityId} not found")
{
    public string EntityName { get; } = entityName;
    public object? EntityId { get; } = entityId;
}

/// <summary>A filter, sort, update or keyset value referenced a field that is not a queryable column.</summary>
public sealed class UnknownFieldException(string entityName, string field)
    : DataAccessException($"{entityName} has no queryable field '{field}'")
{
    public string EntityName { get; } = entityName;
    public string Field { get; } = field;
}

/// <summary>A filter, update or key value cannot be converted to the field's type, or the operator does not fit the field.</summary>
public sealed class InvalidFilterValueException(string message, Exception? inner = null)
    : DataAccessException(message, inner);

/// <summary>Bad page number, page size or keyset values.</summary>
public sealed class InvalidPageRequestException(string message, Exception? inner = null)
    : DataAccessException(message, inner);

/// <summary>The cursor is malformed, was tampered with, or was issued for another sort order.</summary>
public sealed class InvalidCursorException(string message, Exception? inner = null)
    : DataAccessException(message, inner);
