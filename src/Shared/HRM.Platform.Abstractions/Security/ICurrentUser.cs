namespace HRM.Platform.Abstractions.Security;

/// <summary>The current caller. Roles and scope come from the HRM database, not from the IdP (ADR-016).</summary>
public interface ICurrentUser
{
    long UserId { get; }
    bool IsAuthenticated { get; }
    bool IsInRole(string role);
}
