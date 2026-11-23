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

namespace HRM.Onboarding.Features.UpdatePrepTask;

internal sealed class UpdatePrepTaskHandler(
    IProcessRepository processes,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IClock clock,
    WorkSchedule schedule)
    : IRequestHandler<UpdatePrepTaskCommand, Result<PrepTaskResponse>>
{
    public async Task<Result<PrepTaskResponse>> Handle(UpdatePrepTaskCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(currentUser))
        {
            return Result<PrepTaskResponse>.Failure(ErrorCodes.AccessDenied, OnboardingAccess.Denied("cập nhật việc chuẩn bị"));
        }

        var process = await processes.FindByPrepTaskAsync(request.PrepTaskId, cancellationToken);
        if (process is null)
        {
            return Result<PrepTaskResponse>.Failure(ErrorCodes.ResourceNotFound, OnboardingErrors.PrepTaskNotFound(request.PrepTaskId));
        }

        var now = clock.UtcNow;
        var updated = process.UpdatePrepTask(request.PrepTaskId, request.Patch, currentUser.UserId, now);
        if (updated.IsFailure)
        {
            return OnboardingErrors.Forward<PrepTaskResponse>(updated);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<PrepTaskResponse>.Success(ProcessMapper.ToPrepTask(updated.Value, schedule, now));
    }
}
