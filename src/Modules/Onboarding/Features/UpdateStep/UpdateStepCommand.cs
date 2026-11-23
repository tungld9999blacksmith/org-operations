using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.UpdateStep;

/// <summary>Sửa chặng khi process còn Nháp; hạn được tính lại. Operation <c>updateStep</c>.</summary>
internal sealed record UpdateStepCommand(long ProcessId, long StepId, StepDraft Draft) : ICommand<StepResponse>;
