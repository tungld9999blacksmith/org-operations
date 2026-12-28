using HRM.Offboarding.Common.Email;

namespace HRM.Offboarding.Features.CreateOffboardingStepTicket;

internal sealed class CreateOffboardingStepTicketHandler(
    CaseScope scope, StepOwnership ownership, StepTickets stepTickets, IExecutionTickets tickets, IRecordRepository records, NameBookFactory names,
    IOutbox outbox, IAuditLog audit, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock, OffboardingSchedule schedule)
    : IRequestHandler<CreateOffboardingStepTicketCommand, Result<OffboardingTicketResponse>>
{
    public async Task<Result<OffboardingTicketResponse>> Handle(CreateOffboardingStepTicketCommand request, CancellationToken cancellationToken)
    {
        var loaded = await scope.LoadForHrAsync(request.CaseId, "create tickets", cancellationToken);
        if (loaded.IsFailure)
        {
            return Fail.Forward<OffboardingTicketResponse>(loaded);
        }

        var process = loaded.Value;
        if (process.FindStep(request.StepId) is not { } step)
        {
            return Fail.NotFound<OffboardingTicketResponse>("Step", request.StepId);
        }

        if (process is not { IsPublished: true, IsOpen: true })
        {
            return Fail.Conflict<OffboardingTicketResponse>("Tickets can be sent while the case is running. Publish the case first.");
        }

        if (step.HasOpenTicket)
        {
            return Fail.Conflict<OffboardingTicketResponse>("The step already has an open ticket. Change the owner to replace it.", $"step:{step.Id}");
        }

        var ticket = request.Body;
        var recipient = ticket.Recipient;
        if (await ownership.CheckAsync(process, step, recipient, "recipient.", cancellationToken) is { } error)
        {
            return Result<OffboardingTicketResponse>.Failure(error.Code, error);
        }

        var now = clock.UtcNow;
        if (ticket.AcceptDueAt <= now)
        {
            return Fail.Invalid<OffboardingTicketResponse>("Select an acceptance deadline in the future.", "acceptDueAt");
        }

        var isPerson = recipient.Mode == OwnerMode.Person;
        var assigned = process.AssignStep(step, isPerson ? recipient.UserId : null, isPerson ? null : recipient.DepartmentId, user.UserId, now);
        if (assigned.IsFailure)
        {
            return Fail.Forward<OffboardingTicketResponse>(assigned);
        }

        if (ticket.Template is { } template)
        {
            step.SetPurpose(template);
        }

        var source = ticket.DescriptionSource ?? DescriptionSource.Manual;
        var isAi = source == DescriptionSource.Ai;
        var sent = await stepTickets.SendAsync(process, step, ticket.Title, ticket.Description, source, ticket.AcceptDueAt, cancellationToken);
        records.Add(LibraryItem.Export(process.Id, "TICKET", $"{sent.Code} {ticket.Title}", ticket.Description, null, isAi, user.UserId, now));
        if (ticket is { SendEmail: true, Email: { } email })
        {
            foreach (var address in email.To!.Select(a => a.Trim()).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                outbox.Add(new OffboardingEmailRequested(address, email.Subject!.Trim(), email.Body!.Trim(), now));
            }

            records.Add(LibraryItem.Export(process.Id, "EMAIL", email.Subject!, email.Body, null, isAi, user.UserId, now));
        }

        audit.Add("STEP_TICKET_CREATED", "offboarding_step", step.Id, sent.Code);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        var created = (await tickets.ListByProcessAsync([StepTickets.StepModule], process.Id, cancellationToken)).First(t => t.Id == sent.Id);
        var book = await names.ForAsync([created.AssigneeId], cancellationToken);
        return Result.Success(new OffboardingTicketResponse(
            created.Id, created.Code, created.Status, book.PersonOrDepartment(created.AssigneeId, created.DepartmentId), created.DueAt,
            schedule.StatusOf(created.DueAt, created.CompletedAt, now), created.CompletedAt));
    }
}
