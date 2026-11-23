using HRM.Onboarding.Common.Responses;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.UpdateProcess;

/// <summary>
/// Sửa tên process. <c>Version</c> là khoá lạc quan (null = không kiểm). Operation <c>updateProcess</c>.
/// Ghi chú (<c>notes</c>) trong openapi chưa được lưu ở bản này.
/// </summary>
internal sealed record UpdateProcessCommand(long ProcessId, string? Name, int? Version) : ICommand<ProcessDetailResponse>;
