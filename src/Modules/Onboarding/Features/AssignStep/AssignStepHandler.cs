using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Features.AssignStep;

internal sealed class AssignStepHandler(
    IProcessRepository processes, StepOwnership ownership, StepTickets stepTickets, IExecutionTickets tickets, ResponseBuilder responses,
    IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<AssignStepCommand, Result<StepResponse>>
{
    public async Task<Result<StepResponse>> Handle(AssignStepCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(user))
        {
            return Fail.Denied<StepResponse>("Only HR Onboarding can assign steps.");
        }

        if (await processes.FindAsync(request.ProcessId, cancellationToken) is not { } process)
        {
            return Fail.NotFound<StepResponse>("Process", request.ProcessId);
        }

        if (process.FindActiveStep(request.StepId) is not { } step)
        {
            return Fail.NotFound<StepResponse>("Step", request.StepId);
        }

        var owner = request.Owner;
        var error = await ownership.CheckAsync(
            process, step, owner.Mode, owner.UserId, owner.DepartmentId, owner.ConfirmBusy == true, "", cancellationToken);
        if (error is not null)
        {
            return Result<StepResponse>.Failure(error.Code, error);
        }

        var hadOpenTicket = step.HasOpenTicket;
        var assigned = process.AssignOwner(step.Id, owner.Mode == OwnerMode.Person ? owner.UserId : null,
            owner.Mode == OwnerMode.Dept ? owner.DepartmentId : null, user.UserId, clock.UtcNow);
        if (assigned.IsFailure)
        {
            return OnboardingErrors.Forward<StepResponse>(assigned);
        }

        if (hadOpenTicket)
        {
            await tickets.CancelOpenAsync(StepTickets.StepModule, step.Id, "The owner of the step changed.", cancellationToken);
        }

        if (process.Status == ProcessStatus.Running)
        {
            await stepTickets.SendDefaultAsync(process, step, cancellationToken);
        }

        audit.Add("STEP_ASSIGNED", "step", step.Id);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<StepResponse>.Success(await responses.StepAsync(process, step, cancellationToken));
    }
}
