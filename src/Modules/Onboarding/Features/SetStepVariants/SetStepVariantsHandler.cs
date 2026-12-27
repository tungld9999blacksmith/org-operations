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

namespace HRM.Onboarding.Features.SetStepVariants;

internal sealed class SetStepVariantsHandler(
    IProcessRepository processes,
    ResponseBuilder responses,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IClock clock)
    : IRequestHandler<SetStepVariantsCommand, Result<StepResponse>>
{
    public async Task<Result<StepResponse>> Handle(SetStepVariantsCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(currentUser))
        {
            return Result<StepResponse>.Failure(ErrorCodes.AccessDenied, OnboardingAccess.Denied("edit per-person values"));
        }

        var process = await processes.FindAsync(request.ProcessId, cancellationToken);
        if (process is null)
        {
            return Result<StepResponse>.Failure(ErrorCodes.ResourceNotFound, OnboardingErrors.ProcessNotFound(request.ProcessId));
        }

        var now = clock.UtcNow;
        var updated = process.SetStepVariants(request.StepId, request.Kind, request.Values, currentUser.UserId, now);
        if (updated.IsFailure)
        {
            return OnboardingErrors.Forward<StepResponse>(updated);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<StepResponse>.Success(await responses.StepAsync(process, updated.Value, cancellationToken));
    }
}
