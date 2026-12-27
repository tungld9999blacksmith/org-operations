namespace HRM.TicketManagement.Features.DeclineTicket;

internal sealed class DeclineTicketValidator : AbstractValidator<DeclineTicketCommand>
{
    public DeclineTicketValidator() =>
        RuleFor(x => x.Reason)
            .Must(r => r is not null && r.Trim().Length is >= 3 and <= 500)
            .WithMessage("Enter the reason for declining (3 to 500 characters).");
}
