using HRM.Onboarding.Common.Responses;
using HRM.Platform.Abstractions.Messaging;

namespace HRM.Onboarding.Features.PublishProcess;

/// <summary>
/// Publishes the process: checks BR-ONB-16 and BR-ONB-01, changes DRAFT → RUNNING, opens a case for each new hire,
/// and calculates deadlines. Operation <c>publishProcess</c>.
/// </summary>
internal sealed record PublishProcessCommand(long ProcessId) : ICommand<ProcessDetailResponse>;
