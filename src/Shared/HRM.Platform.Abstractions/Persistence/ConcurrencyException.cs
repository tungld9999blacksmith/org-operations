namespace HRM.Platform.Abstractions.Persistence;

/// <summary>
/// Hai giao dịch cùng sửa một dòng (cột <c>version</c> đã đổi). Adapter EF Core ném lỗi này thay cho
/// <c>DbUpdateConcurrencyException</c>; host ánh xạ thành 409 BUSINESS_CONFLICT.
/// </summary>
public sealed class ConcurrencyException(string message, Exception? inner = null) : Exception(message, inner);
