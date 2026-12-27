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

namespace HRM.Onboarding.Features.UpdateStep;

internal sealed class UpdateStepHandler(
    IProcessRepository processes,
    IProcessRecordRepository records,
    ResponseBuilder responses,
    IUnitOfWork unitOfWork,
    ICurrentUser currentUser,
    IClock clock,
    WorkSchedule schedule)
    : IRequestHandler<UpdateStepCommand, Result<StepResponse>>
{
    public async Task<Result<StepResponse>> Handle(UpdateStepCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(currentUser))
        {
            return Result<StepResponse>.Failure(ErrorCodes.AccessDenied, OnboardingAccess.Denied("edit steps"));
        }

        var process = await processes.FindAsync(request.ProcessId, cancellationToken);
        if (process is null)
        {
            return Result<StepResponse>.Failure(ErrorCodes.ResourceNotFound, OnboardingErrors.ProcessNotFound(request.ProcessId));
        }

        if (request.Version is { } expected && expected != process.Version)
        {
            return Result<StepResponse>.Failure(ErrorCodes.BusinessConflict, OnboardingErrors.VersionChanged(expected, process.Version));
        }

        if (!await records.AreLibraryItemsAsync(process.Id, request.Draft.DocumentIds ?? [], cancellationToken))
        {
            return Fail.Invalid<StepResponse>("Select documents from the library of this process.", "documentIds");
        }

        var now = clock.UtcNow;
        var updated = process.UpdateStep(request.StepId, request.Draft, schedule, currentUser.UserId, now);
        if (updated.IsFailure)
        {
            return OnboardingErrors.Forward<StepResponse>(updated);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<StepResponse>.Success(await responses.StepAsync(process, updated.Value, cancellationToken));
    }
}
