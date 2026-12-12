using System.Security.Claims;
using HRM.Platform.Abstractions.Security;
using Microsoft.AspNetCore.Http;

namespace HRM.Platform.Infrastructure.Security;

/// <summary>
/// The current caller is taken from <see cref="HttpContext.User"/>. <c>NameIdentifier</c> is the HRM user id.
/// Roles are checked from the role claim; ADR-016 requires roles from the HRM database once IdentityAccess exists (Sprint 1).
/// </summary>
internal sealed class HttpCurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ClaimsPrincipal? Principal => accessor.HttpContext?.User;

    public long UserId =>
        long.TryParse(Principal?.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;

    public bool IsAuthenticated => Principal?.Identity?.IsAuthenticated == true && UserId > 0;

    public bool IsInRole(string role) => Principal?.IsInRole(role) == true;
}
