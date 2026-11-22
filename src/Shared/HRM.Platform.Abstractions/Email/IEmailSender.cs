namespace HRM.Platform.Abstractions.Email;

/// <summary>Gửi email. Chỉ gọi từ consumer của outbox, không gọi trực tiếp trong handler.</summary>
public interface IEmailSender
{
    Task SendAsync(string to, string subject, string htmlBody, CancellationToken cancellationToken = default);
}
