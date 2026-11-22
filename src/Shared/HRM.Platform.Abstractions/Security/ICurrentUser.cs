namespace HRM.Platform.Abstractions.Security;

/// <summary>Người gọi hiện tại. Vai trò và phạm vi lấy từ CSDL HRM, không lấy từ IdP (ADR-016).</summary>
public interface ICurrentUser
{
    long UserId { get; }
    bool IsAuthenticated { get; }
    bool IsInRole(string role);
}
