namespace HRM.Platform.Abstractions.Persistence;

/// <summary>
/// Two transactions edited the same row (the <c>version</c> column changed) or inserted the same unique value. The EF Core adapter
/// throws this error instead of its own; the host maps it to 409 BUSINESS_CONFLICT.
/// </summary>
public sealed class ConcurrencyException(string message, Exception? inner = null) : Exception(message, inner);
