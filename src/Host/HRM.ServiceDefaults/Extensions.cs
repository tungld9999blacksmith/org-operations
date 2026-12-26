using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.ServiceDiscovery;
using OpenTelemetry;
using OpenTelemetry.Exporter;
using OpenTelemetry.Logs;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

namespace Microsoft.Extensions.Hosting;

// Common Aspire services: service discovery, resilience, health checks, OpenTelemetry.
// All logs, metrics and traces go through OpenTelemetry (ADR-020). No separate log sinks (Serilog file, Seq...).
public static class Extensions
{
    private const string HealthEndpointPath = "/health";
    private const string AlivenessEndpointPath = "/alive";

    /// <summary>ActivitySource / Meter collected: HRM code, M.E.AI (GenAI), Semantic Kernel, MCP.</summary>
    private static readonly string[] TelemetrySources =
    [
        "HRM.*",
        "Experimental.Microsoft.Extensions.AI",
        "Microsoft.SemanticKernel*",
        "Experimental.ModelContextProtocol",
    ];

    public static TBuilder AddServiceDefaults<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.ConfigureOpenTelemetry();

        builder.AddDefaultHealthChecks();

        builder.Services.AddServiceDiscovery();

        builder.Services.ConfigureHttpClientDefaults(http =>
        {
            // Turn on resilience by default
            http.AddStandardResilienceHandler();

            // Turn on service discovery by default
            http.AddServiceDiscovery();
        });

        return builder;
    }

    public static TBuilder ConfigureOpenTelemetry<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        // Semantic Kernel emits GenAI spans/metrics (without prompt content).
        AppContext.SetSwitch("Microsoft.SemanticKernel.Experimental.GenAI.EnableOTelDiagnostics", true);

        builder.Logging.AddOpenTelemetry(logging =>
        {
            logging.IncludeFormattedMessage = true;
            logging.IncludeScopes = true;
        });

        builder.Services.AddOpenTelemetry()
            .WithMetrics(metrics =>
            {
                metrics.AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation()
                    .AddMeter(TelemetrySources);
            })
            .WithTracing(tracing =>
            {
                tracing.AddSource(builder.Environment.ApplicationName)
                    .AddSource(TelemetrySources)
                    .AddAspNetCoreInstrumentation(tracing =>
                        // Exclude health check requests from tracing
                        tracing.Filter = context =>
                            !context.Request.Path.StartsWithSegments(HealthEndpointPath)
                            && !context.Request.Path.StartsWithSegments(AlivenessEndpointPath)
                    )
                    .AddHttpClientInstrumentation();
            });

        builder.AddOpenTelemetryExporters();

        return builder;
    }

    /// <summary>
    /// Telemetry export destinations (OTLP):
    /// - OTEL_EXPORTER_OTLP_ENDPOINT: primary destination. Aspire AppHost sets it to the Aspire dashboard; docker-compose sets it to otel-collector.
    /// - OTEL_COLLECTOR_ENDPOINT: secondary destination (OTel Collector → Loki, Tempo, Prometheus) when running with AppHost
    ///   but still want to view them in Grafana. With both, export in parallel.
    /// </summary>
    private static TBuilder AddOpenTelemetryExporters<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        var primary = builder.Configuration["OTEL_EXPORTER_OTLP_ENDPOINT"];
        var collector = builder.Configuration["OTEL_COLLECTOR_ENDPOINT"];
        var hasPrimary = !string.IsNullOrWhiteSpace(primary);
        var hasCollector = !string.IsNullOrWhiteSpace(collector);

        if (hasPrimary && !hasCollector)
        {
            builder.Services.AddOpenTelemetry().UseOtlpExporter();
            return builder;
        }

        if (!hasCollector)
        {
            return builder;
        }

        void Collector(OtlpExporterOptions o)
        {
            o.Endpoint = new Uri(collector!);
            o.Protocol = OtlpExportProtocol.Grpc;
        }

        builder.Services.AddOpenTelemetry()
            .WithTracing(t =>
            {
                if (hasPrimary) t.AddOtlpExporter();
                t.AddOtlpExporter("collector", Collector);
            })
            .WithMetrics(m =>
            {
                if (hasPrimary) m.AddOtlpExporter();
                m.AddOtlpExporter("collector", Collector);
            })
            .WithLogging(l =>
            {
                if (hasPrimary) l.AddOtlpExporter();
                l.AddOtlpExporter("collector", Collector);
            });

        return builder;
    }

    public static TBuilder AddDefaultHealthChecks<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        builder.Services.AddHealthChecks()
            // Add a default liveness check to ensure app is responsive
            .AddCheck("self", () => HealthCheckResult.Healthy(), ["live"]);

        return builder;
    }

    public static WebApplication MapDefaultEndpoints(this WebApplication app)
    {
        // Adding health checks endpoints to applications in non-development environments has security implications.
        // See https://aka.ms/aspire/healthchecks for details before enabling these endpoints in non-development environments.
        // Staging/Production turn them on with HealthChecks:Enabled=true (deployments/compose). The default writer returns
        // only "Healthy"/"Unhealthy" without check details, and the reverse proxy does not route /health or /alive from
        // the Internet; Docker healthchecks and deployments/scripts/smoke-test.sh call them inside the host.
        if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("HealthChecks:Enabled"))
        {
            // All health checks must pass for app to be considered ready to accept traffic after starting
            app.MapHealthChecks(HealthEndpointPath);

            // Only health checks tagged with the "live" tag must pass for app to be considered alive
            app.MapHealthChecks(AlivenessEndpointPath, new HealthCheckOptions
            {
                Predicate = r => r.Tags.Contains("live")
            });
        }

        return app;
    }
}
