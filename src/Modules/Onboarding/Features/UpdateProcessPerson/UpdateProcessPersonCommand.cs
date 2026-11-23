using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.UpdateProcessPerson;

/// <summary>Sửa thông tin người mới khi process còn Nháp. Operation <c>updateProcessPerson</c>.</summary>
internal sealed record UpdateProcessPersonCommand(long ProcessId, long PersonId, PersonPatch Patch)
    : ICommand<ProcessPersonResponse>;
