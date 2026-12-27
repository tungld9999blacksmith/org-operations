# Read HRM traces, logs, and metrics

This document replaces two articles "Observability usage" and "Grafana guide" of EV Care. How to set up the stack is in [../RUN_LOCAL_DEBUG_OBSERVABILITY.md](../RUN_LOCAL_DEBUG_OBSERVABILITY.md). Architecture and decisions: [ADR-020](../../onboarding/docs/architecture/arc42/09-architecture-decisions.md) and [observability/README.md](../../src/observability/README.md).

## 1. Where the signals go

```text
hrm-api (OpenTelemetry SDK, ServiceDefaults)
   │ OTLP gRPC 4317 / HTTP 4318
   ▼
otel-collector ──► Tempo        (trace)     datasource "Tempo"
               ├─► Prometheus   (metric)    datasource "Prometheus"
               ├─► Loki         (log)       datasource "Loki"
               └─► aspire-dashboard          (Aspire UI, port 18888)
postgres, redis ──(collector receivers: infrastructure metrics)──► Prometheus
Grafana (3000) reads all three datasources
```

The service name in the data is `hrm-api`, set with `OTEL_SERVICE_NAME`. Profile `http-infra-otel` and the container `hrm.api` already sets this variable.

The collected sources are: `HRM.*` (ActivitySource and Meter of the module), `Experimental.Microsoft.Extensions.AI`, `Microsoft.SemanticKernel*`, `Experimental.ModelContextProtocol`, plus ASP.NET Core, HttpClient, and the .NET runtime.

Health check (`/health`, `/alive`) are not traced.

## 2. Three places to look

| Place | Use when | Local address |
|---|---|---|
| Grafana → Explore | Find traces by name, query logs, plot metrics | http://localhost:3000 |
| Aspire dashboard | A quick look at the traces of one run, easier while debugging | http://localhost:18888 |
| Visual Studio 2026 | Step-by-step debugging; traces do not need a browser | — |

Grafana runs anonymously with the Admin role (local use only). Do not open this port to the network.

## 3. Find a trace

In Grafana: **Explore** → datasource **Tempo**.

| Purpose | TraceQL |
|---|---|
| All API traces | `{ resource.service.name = "hrm-api" }` |
| Requests slower than 500 ms | `{ resource.service.name = "hrm-api" && duration > 500ms }` |
| Server error requests | `{ resource.service.name = "hrm-api" && span.http.response.status_code >= 500 }` |
| One endpoint | `{ resource.service.name = "hrm-api" && name = "POST /api/v1/onboarding/processes/{processId}/publish" }` |

Each trace has a root span named after the HTTP route and child spans of `HttpClient`, and of EF Core if it is collected.

Search quickly by the `traceId` in an error response: paste the value into the Trace ID box of Tempo.

## 4. Find logs

Datasource **Loki**. Logs from `ILogger` go through OpenTelemetry and have `trace_id` and `span_id`:

| Purpose | LogQL |
|---|---|
| All API logs | `{service_name="hrm-api"}` |
| Error | `{service_name="hrm-api"} \|= "Error"` |
| One request | `{service_name="hrm-api"} \|= "<traceId>"` |
| Logs of one module | `{service_name="hrm-api"} \|= "HRM.Onboarding"` |

Click the value `trace_id` in a log line to open the matching trace in Tempo (the Loki datasource is linked to Tempo by the field `TraceID`).

There are no emails, full names, or Citizen IDs in the logs (see [security-pii.md](../backend/guide/security-pii.md)). If you see personal data in a log, report it and fix the source that writes it.

## 5. View metrics

Datasource **Prometheus**. A few queries to check:

| Purpose | PromQL |
|---|---|
| The API is alive | `up` |
| Requests per second | `sum(rate(http_server_request_duration_seconds_count[1m]))` |
| p95 latency | `histogram_quantile(0.95, sum by (le) (rate(http_server_request_duration_seconds_bucket[5m])))` |
| Metric PostgreSQL (receiver) | `{__name__=~"postgresql.*"}` (the name depends on the receiver version; the exact name is not verified) |
| Metric Redis (receiver) | `{__name__=~"redis.*"}` |

HTTP metric names follow the OpenTelemetry convention. If a name returns nothing, open Explore and use `{__name__=~"http.*"}` or `{__name__=~"postgresql.*"}` to find the right name.

Metrics from Tempo spans (service graph) are written to Prometheus through remote write.

## 6. Links between traces, logs, and metrics

- Trace → log: on the Tempo trace screen, choose **Logs for this span** (Loki datasource). This option appears only when the Tempo datasource is configured to link to Loki; check `observability/grafana/provisioning/datasources/datasources.yaml` if you do not see it.
- Log → trace: click `trace_id` in the log line.
- Metric → trace: exemplars are on (`--enable-feature=exemplar-storage`); click an exemplar point on the chart.

## 7. Dashboards and alerts

- Dashboards: the folder `observability/grafana/provisioning/dashboards/json/` is empty. There is no HRM dashboard yet.
- Alerts: not configured. There is no contact point and no rule.

To add a dashboard: create it in Grafana, export the JSON, put it in the folder above, and commit. The provisioning configuration is read again when Grafana starts.

## 8. When there is no data

| Symptom | Check |
|---|---|
| Tempo is empty | `docker logs hrm-observability-otel-collector-1` has `Exporting failed`? Is the variable `OTEL_EXPORTER_OTLP_ENDPOINT` of the API correct? |
| The API does not send | Does the running profile have `http-infra-otel`? Does the container have `OTEL_EXPORTER_OTLP_ENDPOINT=http://otel-collector:4317`? |
| The collector does not start | `docker compose -f observability/docker-compose.yml ps`; is port 4317 in use? |
| Logs are empty | Loki needs at least one log line with labels; call the API a few times, then try again |
| The postgres/redis receiver reports errors | Infra is not running on `hrm-net`; the receiver can be ignored, traces are not affected |
| Old data is gone | The observability volumes were renamed when the projects were split (`hrm-observability_*`); old telemetry data was not moved |

## 9. Rules for adding telemetry

- Use `ActivitySource` and `Meter` with the name `HRM.<Module>` so that ServiceDefaults collects it.
- Do not put personal data in span names, metric labels, or span attributes.
- Metric labels only use small, fixed sets of values (status code, endpoint name). Do not use `ProcessId`.
- Logs use `ILogger` with a message template: `_logger.LogInformation("ProcessPublished {ProcessId}", id)`. Do not interpolate strings.
