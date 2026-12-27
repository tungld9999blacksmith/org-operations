namespace HRM.TicketManagement.Features.CompleteTicket;

internal sealed class CompleteTicketValidator : AbstractValidator<CompleteTicketCommand>
{
    public CompleteTicketValidator() =>
        RuleFor(x => x.Note).MaximumLength(1000).WithMessage("The note can have at most 1000 characters.");
}
