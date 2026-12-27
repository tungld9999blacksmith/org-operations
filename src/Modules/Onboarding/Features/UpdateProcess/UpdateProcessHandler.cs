using HRM.Onboarding.Common;
using HRM.Onboarding.Common.Mappers;
using HRM.Onboarding.Common.Responses;
using HRM.Onboarding.Domain;
using HRM.Onboarding.Domain.Repositories;
using HRM.Platform.Abstractions.Persistence;
using HRM.Platform.Abstractions.Security;
using HRM.Platform.Abstractions.Time;
using HRM.SharedKernel;
using MediatR;

namespace HRM.Onboarding.Features.UpdateProcess;

internal sealed class UpdateProcessHandler(
    IProcessRepository processes,
    ResponseBuilder responses,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IClock clock)
    : IRequestHandler<UpdateProcessCommand, Result<ProcessDetailResponse>>
{
    public async Task<Result<ProcessDetailResponse>> Handle(UpdateProcessCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(currentUser))
        {
            return Result<ProcessDetailResponse>.Failure(ErrorCodes.AccessDenied, OnboardingAccess.Denied("edit a process"));
        }

        var process = await processes.FindAsync(request.ProcessId, cancellationToken);
        if (process is null)
        {
            return Result<ProcessDetailResponse>.Failure(ErrorCodes.ResourceNotFound, OnboardingErrors.ProcessNotFound(request.ProcessId));
        }

        if (request.Version is { } expected && expected != process.Version)
        {
            return Result<ProcessDetailResponse>.Failure(ErrorCodes.BusinessConflict,
                OnboardingErrors.VersionChanged(expected, process.Version));
        }

        var now = clock.UtcNow;
        if (request.Name is not null)
        {
            var renamed = process.Rename(request.Name, currentUser.UserId, now);
            if (renamed.IsFailure)
            {
                return OnboardingErrors.Forward<ProcessDetailResponse>(renamed);
            }
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<ProcessDetailResponse>.Success(await responses.ProcessAsync(process, cancellationToken));
    }
}
