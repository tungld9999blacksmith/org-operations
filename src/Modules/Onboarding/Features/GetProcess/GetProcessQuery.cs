using HRM.Onboarding.Common.Responses;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.GetProcess;

/// <summary>Process detail: new hires, steps, preparation tasks. Operation <c>getProcess</c>.</summary>
internal sealed record GetProcessQuery(long ProcessId) : IQuery<ProcessDetailResponse>;
