using HRM.Organization.Interfaces;
using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Features.CreateOutcome;

internal sealed class CreateOutcomeHandler(
    IProcessRepository processes, IOrganizationDirectory directory, ResponseBuilder responses, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<CreateOutcomeCommand, Result<OutcomeResponse>>
{
    public async Task<Result<OutcomeResponse>> Handle(CreateOutcomeCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(user))
        {
            return Fail.Denied<OutcomeResponse>("Only HR Onboarding can add outcomes.");
        }

        if (await processes.FindAsync(request.ProcessId, cancellationToken) is not { } process)
        {
            return Fail.NotFound<OutcomeResponse>("Process", request.ProcessId);
        }

        var (text, type, _) = request.Outcome;
        long? assigneeRef = type == OutcomeAssigneeType.NewHire ? null : long.Parse(request.Outcome.AssigneeRef!);
        var exists = type switch
        {
            OutcomeAssigneeType.User => await directory.FindEmployeeAsync(assigneeRef!.Value, cancellationToken) is not null,
            OutcomeAssigneeType.Dept => (await directory.ListDepartmentsAsync(cancellationToken)).Any(d => d.Id == assigneeRef),
            _ => true,
        };
        if (!exists)
        {
            return Fail.Invalid<OutcomeResponse>("Select an existing person or department.", "assigneeRef");
        }

        var added = process.AddOutcome(request.StepId, text, type, assigneeRef, user.UserId, clock.UtcNow);
        if (added.IsFailure)
        {
            return OnboardingErrors.Forward<OutcomeResponse>(added);
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<OutcomeResponse>.Success(await responses.OutcomeAsync(process, added.Value.Id, cancellationToken));
    }
}
