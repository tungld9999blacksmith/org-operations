using HRM.Platform.Infrastructure.Observability;

namespace HRM.Platform.Infrastructure.Http;

/// <summary>Chuyển X-Correlation-Id sang request HTTP ra ngoài (AI, Teams, Graph) để truy vết xuyên hệ thống.</summary>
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
