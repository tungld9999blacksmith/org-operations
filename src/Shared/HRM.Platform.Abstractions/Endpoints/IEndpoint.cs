using Microsoft.AspNetCore.Routing;

namespace HRM.Platform.Abstractions.Endpoints;

/// <summary>One Minimal API endpoint file for a feature. Contains no business logic.</summary>
public interface IEndpoint
{
    void Map(IEndpointRouteBuilder app);
}
