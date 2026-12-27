using System.Net;
using HRM.Notifications.Interfaces;
using HRM.Platform.Abstractions.Email;

namespace HRM.Onboarding.Common.Email;

internal static class MailHtml
{
    /// <summary>HR types plain text: encode it, so nothing in it can act as HTML.</summary>
    public static string From(string text) => WebUtility.HtmlEncode(text.ReplaceLineEndings("\n")).Replace("\n", "<br>", StringComparison.Ordinal);
}

internal sealed class TicketEmailRequestedHandler(IEmailSender sender) : IIntegrationEventHandler<TicketEmailRequested>
{
    public Task HandleAsync(TicketEmailRequested integrationEvent, CancellationToken cancellationToken) =>
        sender.SendAsync(integrationEvent.To, integrationEvent.Subject, MailHtml.From(integrationEvent.Body), cancellationToken);
}

/// <summary>Delivers a queued mail and records the result. A failure is saved, then thrown again so the outbox retries.</summary>
internal sealed class OnboardingMailQueuedHandler(ICaseRecordRepository records, IEmailSender sender, INotifier notifier, IUnitOfWork unitOfWork, IClock clock)
    : IIntegrationEventHandler<OnboardingMailQueued>
{
    public async Task HandleAsync(OnboardingMailQueued integrationEvent, CancellationToken cancellationToken)
    {
        if (await records.FindMailAsync(integrationEvent.MailKey, cancellationToken) is not { Status: not MailStatus.Sent } mail)
        {
            return;
        }

        try
        {
            foreach (var address in mail.Recipients.Skip(mail.DeliveredCount).ToList())
            {
                await sender.SendAsync(address, mail.Subject, MailHtml.From(mail.Body), cancellationToken);
                mail.MarkDelivered(clock.UtcNow);
                await unitOfWork.SaveChangesAsync(cancellationToken);
            }
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            // Once, at the first failure; the outbox keeps trying.
            if (mail.Status != MailStatus.Failed)
            {
                notifier.ToRole(OnboardingRoles.OnbHr, "MAIL_FAILED", "A mail to a new hire could not be sent. Check the address.",
                    $"/onboarding/cases/{mail.CaseId}");
            }

            mail.MarkFailed();
            await unitOfWork.SaveChangesAsync(cancellationToken);
            throw;
        }
    }
}
