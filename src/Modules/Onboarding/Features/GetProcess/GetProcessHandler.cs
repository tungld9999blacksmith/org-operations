using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Mappers;
using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain;
using HRM.Onboarding.Domain.Repositories;
using HRM.Platform.Abstractions.Security;
using HRM.Platform.Abstractions.Time;
using HRM.SharedKernel;
using MediatR;

namespace HRM.Onboarding.Features.GetProcess;

internal sealed class GetProcessHandler(
    IProcessRepository processes,
    ICurrentUser currentUser,
    IClock clock,
    WorkSchedule schedule)
    : IRequestHandler<GetProcessQuery, Result<ProcessDetailResponse>>
{
    public async Task<Result<ProcessDetailResponse>> Handle(GetProcessQuery request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanView(currentUser))
        {
            return Result<ProcessDetailResponse>.Failure(ErrorCodes.AccessDenied, OnboardingAccess.Denied("view a process"));
        }

        var process = await processes.FindAsync(request.ProcessId, cancellationToken);
        if (process is null)
        {
            return Result<ProcessDetailResponse>.Failure(ErrorCodes.ResourceNotFound, OnboardingErrors.ProcessNotFound(request.ProcessId));
        }

        return Result<ProcessDetailResponse>.Success(ProcessMapper.ToDetail(process, schedule, clock.UtcNow));
    }
}
