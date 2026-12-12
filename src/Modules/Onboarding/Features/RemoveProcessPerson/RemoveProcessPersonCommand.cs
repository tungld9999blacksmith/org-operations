using HRM.Onboarding.Common.Responses;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.RemoveProcessPerson;

/// <summary>
/// Removes a new hire (status REMOVED, with a reason). Only while the process is Draft; removing after publishing needs BR-ONB-12 (later sprint).
/// Operation <c>removeProcessPerson</c>.
/// </summary>
internal sealed record RemoveProcessPersonCommand(long ProcessId, long PersonId, string Reason)
    : ICommand<ProcessPersonResponse>;
