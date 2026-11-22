using Microsoft.AspNetCore.Routing;

namespace HRM.Platform.Abstractions.Endpoints;

/// <summary>Một file endpoint Minimal API của một feature. Không chứa nghiệp vụ.</summary>
public interface IEndpoint
{
    void Map(IEndpointRouteBuilder app);
}
