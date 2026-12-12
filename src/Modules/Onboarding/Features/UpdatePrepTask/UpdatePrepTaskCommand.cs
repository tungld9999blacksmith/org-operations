using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.UpdatePrepTask;

/// <summary>
/// Updates a preparation task: complete, reopen, "Not applicable" (with a reason, BR-ONB-04), change the responsible party.
/// Operation <c>updatePrepTask</c>. Assignees updating their own tasks is not yet supported: HR only for now.
/// </summary>
internal sealed record UpdatePrepTaskCommand(long PrepTaskId, PrepTaskPatch Patch) : ICommand<PrepTaskResponse>;
