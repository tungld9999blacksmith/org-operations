namespace HRM.Offboarding.Common;

/// <summary>Short forms of the failures every handler returns.</summary>
internal static class Fail
{
    public static Result<T> Denied<T>(string message) => Of<T>(ErrorCodes.AccessDenied, message, null);

    public static Result<T> NotFound<T>(string what, long id) => Of<T>(ErrorCodes.ResourceNotFound, $"{what} not found: {id}.", null);

    public static Result<T> Invalid<T>(string message, string target) => Of<T>(ErrorCodes.ValidationFailed, message, target);

    public static Result<T> Conflict<T>(string message, string? target = null) => Of<T>(ErrorCodes.BusinessConflict, message, target);

    public static Result<T> Of<T>(string code, string message, string? target) => Result<T>.Failure(code, new Error(code, message, target));

    public static Result<T> Forward<T>(Result source) => Result<T>.Failure(source.ErrorCode!, source.Errors.ToArray());
}
