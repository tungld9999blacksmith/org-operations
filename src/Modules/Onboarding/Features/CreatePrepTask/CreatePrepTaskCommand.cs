using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.CreatePrepTask;

/// <summary>Thêm việc chuẩn bị vào process Nháp. Operation <c>createPrepTask</c>.</summary>
internal sealed record CreatePrepTaskCommand(long ProcessId, PrepTaskDraft Draft) : ICommand<PrepTaskResponse>;
