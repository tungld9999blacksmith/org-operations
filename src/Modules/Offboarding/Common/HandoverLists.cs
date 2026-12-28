namespace HRM.Offboarding.Common;

/// <summary>The handover of one leaver as a response, and the checks both writers share.</summary>
internal sealed class HandoverLists(
    IRecordRepository records, ResponseBuilder responses, IOrganizationDirectory directory,
    Microsoft.Extensions.Options.IOptions<Interfaces.OffboardingOptions> options, IClock clock, OffboardingSchedule schedule)
{
    public static readonly string[] WriterRoles = [OffboardingRoles.Leaver, OffboardingRoles.LineManager];

    public static bool CanWrite(CaseViewer viewer, Leaver leaver) => viewer.Self?.Id == leaver.Id || viewer.Manages(leaver);

    public async Task<HandoverListResponse> ToResponseAsync(Leaver leaver, CancellationToken cancellationToken)
    {
        var items = await records.ListAsync<HandoverItem>([leaver.Id], cancellationToken);
        var sessions = await records.ListAsync<HandoverSession>([leaver.Id], cancellationToken);
        var mapper = await responses.RecordsAsync(
            items.Select(i => (long?)i.ReceiverId).Concat(sessions.Select(s => (long?)s.ReceiverId)), cancellationToken);
        return new HandoverListResponse(
            items.OrderBy(i => i.DueAt).ThenBy(i => i.Id).Select(mapper.ToResponse).ToList(),
            sessions.OrderBy(s => s.StartAt).Select(mapper.ToResponse).ToList(), leaver.HandoverConfirmedAt);
    }

    /// <returns>What to fix, or null when the item can be saved.</returns>
    public async Task<Error?> CheckAsync(OffboardingProcess process, Leaver leaver, HandoverItemBody body, CancellationToken cancellationToken)
    {
        if (await ReceiverProblemAsync(process, leaver, body.ReceiverId, cancellationToken) is { } receiver)
        {
            return receiver;
        }

        // D-OFB-04 may decide that the content of the handover is not stored here.
        if (!options.Value.AllowHandoverDetails && (!string.IsNullOrWhiteSpace(body.Details) || !string.IsNullOrWhiteSpace(body.Link)))
        {
            return Invalid("Details and links are not stored in this system. Remove them.", "details");
        }

        if (body.DueDate is { } dueDate && (dueDate < schedule.LocalDate(clock.UtcNow) || dueDate > process.LastWorkingDay))
        {
            return Invalid("Select a date from today to the last working day.", "dueDate");
        }

        return null;
    }

    public async Task<Error?> ReceiverProblemAsync(OffboardingProcess process, Leaver leaver, long receiverId, CancellationToken cancellationToken) =>
        receiverId == leaver.EmployeeId ? Invalid("Select somebody else as the receiver.", "receiverId")
        : process.CurrentLeavers.Any(l => l.EmployeeId == receiverId) ? Invalid("This person is leaving too. Select somebody else.", "receiverId")
        : await directory.FindEmployeeAsync(receiverId, cancellationToken) is not { IsActive: true }
            ? Invalid("Select a receiver who works here.", "receiverId")
            : null;

    private static Error Invalid(string message, string target) => new(ErrorCodes.ValidationFailed, message, target);
}

/// <summary>Validation shared by the create and the update of a handover item.</summary>
internal sealed class HandoverItemBodyValidator : AbstractValidator<HandoverItemBody>
{
    public HandoverItemBodyValidator()
    {
        RuleFor(x => x.Kind).IsInEnum().WithMessage("Select the kind.").OverridePropertyName("kind");
        RuleFor(x => x.Title).NotEmpty().WithMessage("Enter the title.")
            .MaximumLength(HandoverItem.MaxTitleLength).WithMessage("The title can have at most 200 characters.").OverridePropertyName("title");
        RuleFor(x => x.Details).MaximumLength(HandoverItem.MaxDetailsLength).WithMessage("The details can have at most 4000 characters.")
            .OverridePropertyName("details");
        RuleFor(x => x.Link).MaximumLength(HandoverItem.MaxLinkLength).WithMessage("The link can have at most 1000 characters.")
            .Must(l => string.IsNullOrWhiteSpace(l) || (Uri.TryCreate(l.Trim(), UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps))
            .WithMessage("Enter a link that starts with https://.").OverridePropertyName("link");
    }
}
