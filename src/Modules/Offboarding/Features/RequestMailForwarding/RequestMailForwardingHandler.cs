using HRM.Offboarding.Interfaces;
using Microsoft.Extensions.Options;

namespace HRM.Offboarding.Features.RequestMailForwarding;

internal sealed class RequestMailForwardingHandler(
    CaseScope scope, IRecordRepository records, IOrganizationDirectory directory, CaseNotices notices, IAuditLog audit, ResponseBuilder responses,
    IUnitOfWork unitOfWork, ICurrentUser user, IClock clock, OffboardingSchedule schedule, IOptions<OffboardingOptions> options)
    : IRequestHandler<RequestMailForwardingCommand, Result<AccessRevocationResponse>>
{
    private static readonly string[] Roles = [OffboardingRoles.LineManager];

    public async Task<Result<AccessRevocationResponse>> Handle(RequestMailForwardingCommand request, CancellationToken cancellationToken)
    {
        if (!Roles.Any(user.IsInRole))
        {
            return Fail.Denied<AccessRevocationResponse>("Only the line manager can request mail forwarding.");
        }

        var access = await records.FindAsync<AccessRevocation>(request.RevocationId, cancellationToken);
        var loaded = access is null ? null : await scope.LoadLeaverAsync(access.LeaverId, Roles, (v, l) => v.Manages(l), cancellationToken);
        if (access is null || loaded!.IsFailure)
        {
            return Fail.NotFound<AccessRevocationResponse>("Account", request.RevocationId);
        }

        var (process, leaver, _) = loaded.Value;
        if (!process.AcceptsWork)
        {
            return Fail.Conflict<AccessRevocationResponse>("The case is closed.");
        }

        if (!access.IsMailbox)
        {
            return Fail.Conflict<AccessRevocationResponse>("Only a mailbox can be forwarded. Select the email account.");
        }

        var until = request.Body.Until;
        var limit = process.LastWorkingDay.AddDays(options.Value.ForwardingMaxDays);
        if (until <= schedule.LocalDate(clock.UtcNow) || until > limit)
        {
            return Fail.Invalid<AccessRevocationResponse>($"Select a date after today and up to {TimeParser.Format(limit)}.", "until");
        }

        // Mail of the company goes only to somebody who takes over the work.
        var receivers = (await records.ListAsync<HandoverItem>([leaver.Id], cancellationToken))
            .Where(i => i.Status != HandoverStatus.Draft).Select(i => i.ReceiverId);
        var people = await directory.GetEmployeesAsync(receivers.Append(user.UserId), cancellationToken);
        var allowed = people.Values.Where(p => p.IsActive && p.Email is not null).ToList();
        var forwardTo = string.IsNullOrWhiteSpace(request.Body.ForwardTo)
            ? people.GetValueOrDefault(user.UserId)?.Email
            : allowed.FirstOrDefault(p => string.Equals(p.Email, request.Body.ForwardTo.Trim(), StringComparison.OrdinalIgnoreCase))?.Email;
        if (forwardTo is null)
        {
            return Fail.Invalid<AccessRevocationResponse>("Use your own email or the email of a handover receiver.", "forwardTo");
        }

        access.Forward(until, forwardTo, user.UserId);
        await notices.ToDepartmentAsync(DepartmentCodes.InformationTechnology, "MAIL_FORWARDING_REQUESTED",
            $"Forward the mailbox of {leaver.FullName} until {TimeParser.Format(until)}", Links.Case(process.Id), cancellationToken);
        audit.Add("MAIL_FORWARDING_REQUESTED", "access_revocation", access.Id, until.ToString("O"));
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Result.Success((await responses.RecordsAsync([access.DoneBy], cancellationToken)).ToResponse(access));
    }
}
