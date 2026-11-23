using System.Security.Claims;
using HRM.Platform.Abstractions.Security;
using Microsoft.AspNetCore.Http;

namespace HRM.Platform.Infrastructure.Security;

/// <summary>
/// Người gọi hiện tại lấy từ <see cref="HttpContext.User"/>. <c>NameIdentifier</c> là mã người dùng HRM.
/// Vai trò được kiểm từ claim role; ADR-016 yêu cầu vai trò lấy từ CSDL HRM khi có IdentityAccess (Sprint 1).
/// </summary>
internal sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public long UserId =>
        long.TryParse(Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true && UserId > 0;

    public bool IsInRole(string role) => Principal?.IsInRole(role) == true;
}
