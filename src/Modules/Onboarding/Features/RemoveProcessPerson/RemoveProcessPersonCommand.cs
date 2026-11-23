using HRM.Onboarding.Common.Responses;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.RemoveProcessPerson;

/// <summary>
/// Gỡ người mới (trạng thái REMOVED, có lý do). Chỉ khi process còn Nháp; gỡ sau phát hành cần BR-ONB-12 (sprint sau).
/// Operation <c>removeProcessPerson</c>.
/// </summary>
internal sealed record RemoveProcessPersonCommand(long ProcessId, long PersonId, string Reason)
    : ICommand<ProcessPersonResponse>;
