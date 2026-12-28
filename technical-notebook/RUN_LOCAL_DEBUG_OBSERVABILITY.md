# Run the local observability stack (LGTM + OTel Collector)

How to set up the observability stack to view backend traces, logs, and metrics in Grafana. The stack is a separate Docker project, file `hrm/src/observability/docker-compose.yml`. The backend sends OTLP to the collector; the collector fans out to Tempo, Loki, Prometheus, and the Aspire dashboard.

Architecture reference: [observability/README.md](../src/observability/README.md) and ADR-020 in `onboarding/docs/architecture/arc42/09-architecture-decisions.md`.

## 1. Components

| Service | Role | Address on the machine |
|---|---|---|
| `otel-collector` | Receives OTLP (gRPC 4317, HTTP 4318), splits traces / metrics / logs. Reads `postgres` and `redis` metrics through the `hrm-net` network | 4317, 4318, health 13133 |
| `tempo` | Stores traces (TraceQL) | API 3200 |
| `loki` | Stores logs (LogQL) | 3100 |
| `prometheus` | Stores metrics (PromQL) | 9090 |
| `grafana` | UI: Explore, dashboards, linking trace–log–metric | http://localhost:3000 |
| `aspire-dashboard` | Aspire UI (traces, logs, metrics the Aspire way) | http://localhost:18888 |
| `langfuse` (optional) | Observes AI agent spans | see `observability/README.md` |

Grafana allows anonymous access with the Admin role (local use only). Tempo, Loki, and Prometheus data is in the volumes `hrm-observability_*`.

## 2. Preparation

- The infrastructure is running: [RUN_LOCAL_DEBUG_INFRA.md](RUN_LOCAL_DEBUG_INFRA.md) section 3. The collector needs `hrm-net` to exist; otherwise the command `up` reports `network hrm-net not found`.
- Docker Desktop is running.

## 3. Start the stack

```powershell
cd C:\Users\Administrator\Documents\projects\human-resource\hrm\src
docker compose -f observability/docker-compose.yml up -d
```

Check:

```powershell
docker compose -f observability/docker-compose.yml ps
curl http://localhost:13133                 # collector: {"status":"Server available",...}
curl http://localhost:3000/api/health       # Grafana: 200
```

See whether the collector received data (after the backend sends telemetry):

```powershell
docker logs hrm-observability-otel-collector-1 2>&1 | Select-String "Traces|Logs|Metrics|Exporting failed"
```

Correct when there are `Traces`, `Logs`, `Metrics` lines and no prolonged `Exporting failed`.

## 4. Connect the backend to the collector

Choose one of two ways:

- **Visual Studio 2026**: run the profile `http-infra-otel` (already has `OTEL_EXPORTER_OTLP_ENDPOINT=http://localhost:4317`). Details: [RUN_LOCAL_DEBUG_BACKEND_VS2026.md](RUN_LOCAL_DEBUG_BACKEND_VS2026.md).
- **Backend in the container** (`hrm/src/docker-compose.yml`): already sets `OTEL_EXPORTER_OTLP_ENDPOINT=http://otel-collector:4317`. You only need `observability` running with it `hrm-net`.

Check that the backend sends telemetry: call a few APIs (for example `GET /api/v1/onboarding/processes` with `X-Dev-User-Id: 1`, `X-Dev-Roles: ONB_HR`), then in Grafana → **Explore** → Tempo, service `hrm-api`.

## 5. Query in Grafana

| Source | Datasource | Example query |
|---|---|---|
| Tempo | Tempo | Service `hrm-api`; TraceQL `{ resource.service.name = "hrm-api" }` |
| Loki | Loki | `{service_name="hrm-api"}` |
| Prometheus | Prometheus | `up` |

Backend logs have `trace_id`. Click this value in Loki to open the trace in Tempo.

## 6. Stop

```powershell
docker compose -f observability/docker-compose.yml stop     # keep data
docker compose -f observability/docker-compose.yml down     # remove containers, keep volumes
```

Telemetry data is dev data; delete the volumes when you do not need the history:

```powershell
docker compose -f observability/docker-compose.yml down -v
```

## 7. Incidents

| Symptom | Cause | How to handle |
|---|---|---|
| `network hrm-net not found` | Infra compose has not been run | Run `docker compose -f docker-compose.infra.yml up -d` first |
| Port 4317 / 4318 is already in use | A collector of an old version or another process | `Get-NetTCPConnection -LocalPort 4317 -State Listen`; stop that process |
| `Exporting failed` | Tempo, Loki or Prometheus is not ready | `docker logs hrm-observability-tempo-1` (same for loki, prometheus) |
| The collector reports a connection error `postgres:5432` or `redis:6379` | Infra is not running on `hrm-net` | Run infra; this receiver can be ignored when there is no postgres |
| Grafana is empty | The backend has not sent anything, or the time range is wrong | Check that the profile has OTel; choose "Last 15 minutes" |
| Compose reports `include` not found `langfuse/docker-compose.yml` | A file is missing in the repo | Check `observability/langfuse/docker-compose.yml` |
