namespace HRM.Platform.Infrastructure.Email;

/// <summary>The "Email" section of the configuration. The SMTP password goes in the secret store, never committed.</summary>
public sealed class EmailOptions
{
    public const string SectionName = "Email";

    public EmailProvider Provider { get; init; } = EmailProvider.None;
    public string From { get; init; } = "";
    public string Host { get; init; } = "";
    public int Port { get; init; } = 587;
    public bool EnableSsl { get; init; } = true;
    public string UserName { get; init; } = "";
    public string Password { get; init; } = "";
}

public enum EmailProvider
{
    /// <summary>Not configured: sending fails, so a mail is never shown as sent when it was not.</summary>
    None,

    /// <summary>Development only: logs that a mail would be sent, without address or content.</summary>
    Log,

    Smtp,
}
