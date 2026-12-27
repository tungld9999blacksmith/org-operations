using HRM.Onboarding.Common;
using HRM.Onboarding.Domain.Repositories;
using HRM.Platform.Abstractions.Persistence;
using HRM.Platform.Abstractions.Security;
using HRM.Platform.Abstractions.Time;
using HRM.SharedKernel;
using MediatR;

namespace HRM.Onboarding.Features.DeleteStep;

internal sealed class DeleteStepHandler(
    IProcessRepository processes,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IClock clock)
    : IRequestHandler<DeleteStepCommand, Result<Unit>>
{
    public async Task<Result<Unit>> Handle(DeleteStepCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(currentUser))
        {
            return Result<Unit>.Failure(ErrorCodes.AccessDenied, OnboardingAccess.Denied("delete steps"));
        }

        var process = await processes.FindAsync(request.ProcessId, cancellationToken);
        if (process is null)
        {
            return Result<Unit>.Failure(ErrorCodes.ResourceNotFound, OnboardingErrors.ProcessNotFound(request.ProcessId));
        }

        var deleted = process.DeleteStep(request.StepId, currentUser.UserId, clock.UtcNow);
        if (deleted.IsFailure)
        {
            return OnboardingErrors.Forward<Unit>(deleted);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<Unit>.Success(Unit.Value);
    }
}
