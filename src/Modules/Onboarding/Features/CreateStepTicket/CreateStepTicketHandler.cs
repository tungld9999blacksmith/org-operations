using HRM.Onboarding.Common.Email;
using HRM.TicketManagement.Interfaces;

namespace HRM.Onboarding.Features.CreateStepTicket;

internal sealed class CreateStepTicketHandler(
    IProcessRepository processes, IProcessRecordRepository records, StepOwnership ownership, StepTickets stepTickets, ITicketViews views,
    IOutbox outbox, IUnitOfWork unitOfWork, ICurrentUser user, IClock clock)
    : IRequestHandler<CreateStepTicketCommand, Result<ExecutionTicketResponse>>
{
    public async Task<Result<ExecutionTicketResponse>> Handle(CreateStepTicketCommand request, CancellationToken cancellationToken)
    {
        if (!OnboardingAccess.CanManage(user))
        {
            return Fail.Denied<ExecutionTicketResponse>("Only HR Onboarding can create tickets.");
        }

        if (await processes.FindAsync(request.ProcessId, cancellationToken) is not { } process)
        {
            return Fail.NotFound<ExecutionTicketResponse>("Process", request.ProcessId);
        }

        if (process.FindActiveStep(request.StepId) is not { } step)
        {
            return Fail.NotFound<ExecutionTicketResponse>("Step", request.StepId);
        }

        if (step.HasOpenTicket)
        {
            return Fail.Conflict<ExecutionTicketResponse>("The step already has an open ticket. Change the owner to replace it.", $"step:{step.Id}");
        }

        var ticket = request.Ticket;
        var recipient = ticket.Recipient;
        var error = await ownership.CheckAsync(process, step, recipient.Mode, recipient.UserId, recipient.DepartmentId,
            recipient.ConfirmBusy == true, "recipient.", cancellationToken);
        if (error is not null)
        {
            return Result<ExecutionTicketResponse>.Failure(error.Code, error);
        }

        var now = clock.UtcNow;
        if (ticket.AcceptDueAt <= now)
        {
            return Fail.Invalid<ExecutionTicketResponse>("Select an acceptance deadline in the future.", "acceptDueAt");
        }

        var documentIds = ticket.DocumentIds ?? [];
        if (!await records.AreLibraryItemsAsync(process.Id, documentIds, cancellationToken))
        {
            return Fail.Invalid<ExecutionTicketResponse>("Select documents from the library of this process.", "documentIds");
        }

        var suggestion = ticket.AiSuggestionId is { } suggestionId ? await records.FindSuggestionAsync(suggestionId, cancellationToken) : null;
        if (ticket.AiSuggestionId is not null && suggestion?.ProcessId != process.Id)
        {
            return Fail.Invalid<ExecutionTicketResponse>("The AI suggestion does not belong to this process.", "aiSuggestionId");
        }

        var assigned = process.AssignOwner(step.Id, recipient.Mode == OwnerMode.Person ? recipient.UserId : null,
            recipient.Mode == OwnerMode.Dept ? recipient.DepartmentId : null, user.UserId, now);
        if (assigned.IsFailure)
        {
            return OnboardingErrors.Forward<ExecutionTicketResponse>(assigned);
        }

        step.AttachDocuments(documentIds);
        if (suggestion is { Status: SuggestionStatus.Pending })
        {
            suggestion.Apply(user.UserId, now);
        }

        var source = suggestion is not null ? DescriptionSource.Ai : ticket.DescriptionSource ?? DescriptionSource.Manual;
        var sent = await stepTickets.SendAsync(
            process, step, ticket.Title, ticket.Description, source, suggestion?.Id, ticket.AcceptDueAt, cancellationToken);
        records.Add(LibraryItem.Export(process.Id, "TICKET", $"{sent.Code} {ticket.Title}", $"step:{step.Id}", ticket.Description,
            source == DescriptionSource.Ai, user.UserId, now));

        if (ticket is { SendEmail: true, Email: { } email })
        {
            foreach (var address in email.To!.Concat(email.Cc ?? []).Select(a => a.Trim()).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                outbox.Add(new TicketEmailRequested(address, email.Subject!.Trim(), email.Body!.Trim(), now));
            }

            records.Add(LibraryItem.Export(process.Id, "EMAIL", email.Subject!, sent.Code, email.Body!, source == DescriptionSource.Ai, user.UserId, now));
        }

        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result<ExecutionTicketResponse>.Success((await views.GetAsync(sent.Id, cancellationToken))!);
    }
}
