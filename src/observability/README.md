# Observability — OpenTelemetry + Aspire + LGTM

Mọi log, metric, trace của HRM đi qua **OpenTelemetry (OTLP)** (ADR-020). Có hai nơi xem, dùng song song:

| Nơi xem | Dùng khi | Nguồn |
|---|---|---|
| **Aspire dashboard** | Dev hằng ngày: xem nhanh trace, log có cấu trúc, metric của từng lần chạy | AppHost tự bật; khi chạy docker là container `aspire-dashboard` (http://localhost:18888) |
| **Grafana** (Loki, Tempo, Prometheus) | Lưu lâu, truy vấn, dashboard, cảnh báo, nhảy metric → trace → log | Stack trong thư mục này (http://localhost:3000) |

```text
hrm-api (.NET, OpenTelemetry SDK) ──OTLP──► otel-collector ──► Tempo      (trace)
hrm-web (trình duyệt, OTLP/HTTP, giai đoạn sau)   │          ├─► Loki       (log, OTLP native)
chroma (OTel tích hợp)                            │          ├─► Prometheus (metric, OTLP receiver)
receiver postgresql, redis ───────────────────────┘          └─► Aspire dashboard (container)
Tempo metrics-generator ──remote write──► Prometheus (service graph, span metrics)
Grafana ◄── Prometheus · Tempo · Loki (liên kết exemplar / trace_id)
```

## Chạy

| Kịch bản | Lệnh | Telemetry của API |
|---|---|---|
| Dev bằng Aspire, thêm Grafana | `docker compose -f observability/docker-compose.yml up -d`, đặt `Observability:CollectorEndpoint = http://localhost:4317` trong user-secrets của AppHost, rồi `dotnet run --project Host/HRM.AppHost` | Song song: Aspire dashboard (AppHost) + collector |
| Toàn bộ bằng docker | `docker compose up -d --build` (file gốc include file này) | `OTEL_EXPORTER_OTLP_ENDPOINT=http://otel-collector:4317`; collector chia cho LGTM và Aspire dashboard |

| Dịch vụ | URL |
|---|---|
| Grafana | http://localhost:3000 |
| Aspire dashboard (docker) | http://localhost:18888 |
| Prometheus | http://localhost:9090 |
| Collector OTLP | gRPC `localhost:4317`, HTTP `localhost:4318` |

## Quy ước

- Không ghi log ra file hay sink riêng; dùng `ILogger` → OpenTelemetry. Log có `trace_id`, `span_id` để Grafana nối với trace.
- Tên nguồn telemetry: `HRM.<Module>` (ActivitySource, Meter). `ServiceDefaults` thu mọi nguồn `HRM.*`, M.E.AI (`Experimental.Microsoft.Extensions.AI`), Semantic Kernel, MCP.
- Không ghi nội dung prompt, dữ liệu cá nhân vào span/log (`EnableSensitiveData = false`).
- Tag image cố định trong `docker-compose.yml`; nâng cấp thì đổi tag có chủ đích và kiểm tra cấu hình.
- Cấu hình ở đây cho dev / một máy chủ (lưu cục bộ, Grafana ẩn danh). Chạy thật: bật đăng nhập Grafana, đặt retention, chuyển lưu trữ Tempo/Loki sang object storage nếu cần.
