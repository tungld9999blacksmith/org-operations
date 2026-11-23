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

namespace HRM.Onboarding.Features.CreateStep;

internal sealed class CreateStepHandler(
    IProcessRepository processes,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IClock clock,
    WorkSchedule schedule)
    : IRequestHandler<CreateStepCommand, Result<StepResponse>>
{
    public async Task<Result<StepResponse>> Handle(CreateStepCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(currentUser))
        {
            return Result<StepResponse>.Failure(ErrorCodes.AccessDenied, OnboardingAccess.Denied("thêm chặng"));
        }

        var process = await processes.FindAsync(request.ProcessId, cancellationToken);
        if (process is null)
        {
            return Result<StepResponse>.Failure(ErrorCodes.ResourceNotFound, OnboardingErrors.ProcessNotFound(request.ProcessId));
        }

        var now = clock.UtcNow;
        var created = process.AddStep(request.Draft, schedule, currentUser.UserId, now);
        if (created.IsFailure)
        {
            return OnboardingErrors.Forward<StepResponse>(created);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<StepResponse>.Success(ProcessMapper.ToStep(created.Value, schedule, now));
    }
}
