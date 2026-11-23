using HRM.Onboarding.Common.Responses;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.PublishProcess;

/// <summary>
/// Phát hành process: kiểm BR-ONB-16 và BR-ONB-01, chuyển DRAFT → RUNNING, mở hồ sơ cho từng người mới,
/// tính hạn. Operation <c>publishProcess</c>.
/// </summary>
internal sealed record PublishProcessCommand(long ProcessId) : ICommand<ProcessDetailResponse>;
