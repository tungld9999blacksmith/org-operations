using HRM.Onboarding.Common.Responses;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.GetProcess;

/// <summary>Chi tiết process: người mới, chặng, việc chuẩn bị. Operation <c>getProcess</c>.</summary>
internal sealed record GetProcessQuery(long ProcessId) : IQuery<ProcessDetailResponse>;
