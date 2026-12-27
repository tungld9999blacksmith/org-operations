namespace HRM.Notifications.Interfaces;

/// <summary>
/// In-app notifications. They are not email: BR-ONB-10 allows email only when HR clicks Send, reminders and status changes stay in the app.
/// Rows are staged on the caller's transaction.
/// </summary>
public interface INotifier
{
    void ToUser(long userId, string kind, string title, string? link = null);

    /// <summary>For everyone holding a role, for example all of HR. Reading it marks it read for the whole role.</summary>
    void ToRole(string role, string kind, string title, string? link = null);
}
