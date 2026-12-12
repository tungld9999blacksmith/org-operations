using HRM.Platform.Infrastructure.Observability;

namespace HRM.Platform.Infrastructure.Http;

/// <summary>Forwards X-Correlation-Id to outgoing HTTP requests (AI, Teams, Graph) for tracing across systems.</summary>
internal sealed class CorrelationIdDelegatingHandler(CorrelationIdAccessor accessor) : DelegatingHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var id = accessor.CorrelationId;
        if (!string.IsNullOrEmpty(id) && !request.Headers.Contains(CorrelationIdMiddleware.HeaderName))
        {
            request.Headers.TryAddWithoutValidation(CorrelationIdMiddleware.HeaderName, id);
        }

        return base.SendAsync(request, cancellationToken);
    }
}
