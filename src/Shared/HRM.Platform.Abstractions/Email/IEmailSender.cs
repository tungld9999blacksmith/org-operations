namespace HRM.Platform.Abstractions.Email;

/// <summary>Sends email. Called only from the outbox consumer, never directly from a handler.</summary>
public interface IEmailSender
{
    Task SendAsync(string to, string subject, string htmlBody, CancellationToken cancellationToken = default);
}
