# Observability — OpenTelemetry + Aspire + LGTM

All HRM logs, metrics and traces go through **OpenTelemetry (OTLP)** (ADR-020). There are two places to view them, used in parallel:

| Viewer | Use when | Source |
|---|---|---|
| **Aspire dashboard** | Daily development: quick view of traces, structured logs and metrics of each run | Started by AppHost; with docker it is the container `aspire-dashboard` (http://localhost:18888) |
| **Grafana** (Loki, Tempo, Prometheus) | Long retention, queries, dashboards, alerts, jumping from metric → trace → log | The stack in this folder (http://localhost:3000) |

```text
hrm-api (.NET, OpenTelemetry SDK) ──OTLP──► otel-collector ──► Tempo      (trace)
hrm-web (browser, OTLP/HTTP, later phase)         │          ├─► Loki       (logs, native OTLP)
chroma (built-in OTel)                            │          ├─► Prometheus (metrics, OTLP receiver)
receiver postgresql, redis ───────────────────────┘          └─► Aspire dashboard (container)
Tempo metrics-generator ──remote write──► Prometheus (service graph, span metrics)
Grafana ◄── Prometheus · Tempo · Loki (linked by exemplar / trace_id)
```

## Running

| Scenario | Command | API telemetry |
|---|---|---|
| Development with Aspire, plus Grafana | `docker compose -f observability/docker-compose.yml up -d`, set `Observability:CollectorEndpoint = http://localhost:4317` in the AppHost user secrets, then `dotnet run --project Host/HRM.AppHost` | Song song: Aspire dashboard (AppHost) + collector |
| Everything in docker | `docker compose up -d --build` (the root file includes this file) | `OTEL_EXPORTER_OTLP_ENDPOINT=http://otel-collector:4317`; the collector forwards to LGTM and the Aspire dashboard |

| Service | URL |
|---|---|
| Grafana | http://localhost:3000 |
| Aspire dashboard (docker) | http://localhost:18888 |
| Prometheus | http://localhost:9090 |
| Collector OTLP | gRPC `localhost:4317`, HTTP `localhost:4318` |

## Conventions

- Do not write logs to files or separate sinks; use `ILogger` → OpenTelemetry. Logs contain `trace_id`, `span_id` so Grafana can link them to traces.
- Telemetry source names: `HRM.<Module>` (ActivitySource, Meter). `ServiceDefaults` collects every source `HRM.*`, M.E.AI (`Experimental.Microsoft.Extensions.AI`), Semantic Kernel, MCP.
- Do not write prompt content or personal data to spans/logs (`EnableSensitiveData = false`).
- Image tags are pinned in `docker-compose.yml`; when upgrading, change the tag deliberately and check the configuration.
- The configuration here is for development / a single server (local storage, anonymous Grafana). For real use: enable Grafana login, set retention, and move Tempo/Loki storage to object storage if needed.
