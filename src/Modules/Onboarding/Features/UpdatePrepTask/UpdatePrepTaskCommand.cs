using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.UpdatePrepTask;

/// <summary>
/// Cập nhật việc chuẩn bị: hoàn thành, mở lại, "Không áp dụng" (kèm lý do, BR-ONB-04), đổi bên thực hiện.
/// Operation <c>updatePrepTask</c>. Quyền người được giao tự cập nhật việc của mình chưa có: hiện chỉ HR.
/// </summary>
internal sealed record UpdatePrepTaskCommand(long PrepTaskId, PrepTaskPatch Patch) : ICommand<PrepTaskResponse>;
