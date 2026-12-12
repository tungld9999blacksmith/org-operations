# Chạy stack observability local (LGTM + OTel Collector)

Hướng dẫn dựng stack quan sát để xem trace, log và metric của backend trên Grafana. Stack là project Docker riêng, file `hrm/src/observability/docker-compose.yml`. Backend gửi OTLP tới collector; collector chia tới Tempo, Loki, Prometheus và Aspire dashboard.

Tham khảo kiến trúc: [observability/README.md](../src/observability/README.md) và ADR-020 trong `onboarding/docs/architecture/arc42/09-architecture-decisions.md`.

## 1. Components

| Service | Vai trò | Địa chỉ trên máy |
|---|---|---|
| `otel-collector` | Receives OTLP (gRPC 4317, HTTP 4318), splits traces / metrics / logs. Reads `postgres` and `redis` metrics through the `hrm-net` network | 4317, 4318, health 13133 |
| `tempo` | Stores traces (TraceQL) | API 3200 |
| `loki` | Stores logs (LogQL) | 3100 |
| `prometheus` | Stores metrics (PromQL) | 9090 |
| `grafana` | UI: Explore, dashboards, linking trace–log–metric | http://localhost:3000 |
| `aspire-dashboard` | Aspire UI (traces, logs, metrics the Aspire way) | http://localhost:18888 |
| `langfuse` (optional) | Observes AI agent spans | see `observability/README.md` |

Grafana cho phép truy cập ẩn danh với quyền Admin (chỉ dùng local). Dữ liệu của Tempo, Loki và Prometheus nằm trong volume `hrm-observability_*`.

## 2. Preparation

- Hạ tầng đã chạy: [RUN_LOCAL_DEBUG_INFRA.md](RUN_LOCAL_DEBUG_INFRA.md) mục 3. Collector cần `hrm-net` tồn tại; nếu chưa có, lệnh `up` báo `network hrm-net not found`.
- Docker Desktop đang chạy.

## 3. Bật stack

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

Xem collector đã nhận dữ liệu chưa (sau khi backend gửi telemetry):

```powershell
docker logs hrm-observability-otel-collector-1 2>&1 | Select-String "Traces|Logs|Metrics|Exporting failed"
```

Correct when there are `Traces`, `Logs`, `Metrics` lines and no prolonged `Exporting failed`.

## 4. Nối backend với collector

Chọn một trong hai cách:

- **Visual Studio 2026**: chạy profile `http-infra-otel` (đã có `OTEL_EXPORTER_OTLP_ENDPOINT=http://localhost:4317`). Chi tiết: [RUN_LOCAL_DEBUG_BACKEND_VS2026.md](RUN_LOCAL_DEBUG_BACKEND_VS2026.md).
- **Backend trong container** (`hrm/src/docker-compose.yml`): đã đặt `OTEL_EXPORTER_OTLP_ENDPOINT=http://otel-collector:4317`. Chỉ cần `observability` chạy cùng `hrm-net`.

Kiểm tra backend có gửi telemetry: gọi vài API (ví dụ `GET /api/v1/onboarding/processes` với `X-Dev-User-Id: 1`, `X-Dev-Roles: ONB_HR`), rồi trong Grafana → **Explore** → Tempo, service `hrm-api`.

## 5. Truy vấn trên Grafana

| Nguồn | Datasource | Truy vấn ví dụ |
|---|---|---|
| Tempo | Tempo | Service `hrm-api`; TraceQL `{ resource.service.name = "hrm-api" }` |
| Loki | Loki | `{service_name="hrm-api"}` |
| Prometheus | Prometheus | `up` |

Log của backend có `trace_id`. Bấm giá trị này trong Loki để mở trace trong Tempo.

## 6. Stop

```powershell
docker compose -f observability/docker-compose.yml stop     # giữ dữ liệu
docker compose -f observability/docker-compose.yml down     # xoá container, giữ volume
```

Dữ liệu telemetry là dữ liệu dev; xoá volume khi không cần giữ lịch sử:

```powershell
docker compose -f observability/docker-compose.yml down -v
```

## 7. Incidents

| Symptom | Cause | How to handle |
|---|---|---|
| `network hrm-net not found` | Infra compose has not been run | Run `docker compose -f docker-compose.infra.yml up -d` first |
| Cổng 4317 / 4318 đã bị chiếm | Collector của phiên bản cũ hoặc tiến trình khác | `Get-NetTCPConnection -LocalPort 4317 -State Listen`; dừng tiến trình đó |
| `Exporting failed` | Tempo, Loki or Prometheus is not ready | `docker logs hrm-observability-tempo-1` (same for loki, prometheus) |
| Collector báo lỗi kết nối `postgres:5432` hoặc `redis:6379` | Infra không chạy trên `hrm-net` | Chạy infra; receiver này bỏ qua được khi không có postgres |
| Grafana trống | Backend chưa gửi, hoặc chọn sai khoảng thời gian | Kiểm tra profile có OTel; chọn "Last 15 minutes" |
| Compose báo `include` không tìm thấy `langfuse/docker-compose.yml` | Thiếu file trong repo | Kiểm tra `observability/langfuse/docker-compose.yml` |
