# Đọc trace, log và metric của HRM

Tài liệu này thay thế hai bài "Observability usage" và "Grafana guide" của EV Care. Cách dựng stack nằm ở [../RUN_LOCAL_DEBUG_OBSERVABILITY.md](../RUN_LOCAL_DEBUG_OBSERVABILITY.md). Kiến trúc và quyết định: [ADR-020](../../onboarding/docs/architecture/arc42/09-architecture-decisions.md) và [observability/README.md](../../src/observability/README.md).

## 1. Tín hiệu đi đâu

```text
hrm-api (OpenTelemetry SDK, ServiceDefaults)
   │ OTLP gRPC 4317 / HTTP 4318
   ▼
otel-collector ──► Tempo        (trace)     datasource "Tempo"
               ├─► Prometheus   (metric)    datasource "Prometheus"
               ├─► Loki         (log)       datasource "Loki"
               └─► aspire-dashboard          (giao diện Aspire, cổng 18888)
postgres, redis ──(receiver của collector: metric hạ tầng)──► Prometheus
Grafana (3000) đọc cả ba datasource
```

Tên dịch vụ trong dữ liệu là `hrm-api`, đặt bằng `OTEL_SERVICE_NAME`. Profile `http-infra-otel` và container `hrm.api` đã đặt biến này.

Các nguồn đo được thu: `HRM.*` (ActivitySource và Meter của module), `Experimental.Microsoft.Extensions.AI`, `Microsoft.SemanticKernel*`, `Experimental.ModelContextProtocol`, cùng ASP.NET Core, HttpClient, runtime .NET.

Health check (`/health`, `/alive`) không được ghi trace.

## 2. Ba nơi xem

| Nơi | Dùng khi | Địa chỉ local |
|---|---|---|
| Grafana → Explore | Tìm trace theo tên, truy vấn log, vẽ metric | http://localhost:3000 |
| Aspire dashboard | Xem nhanh trace của một lượt chạy, dễ hơn khi debug | http://localhost:18888 |
| Visual Studio 2026 | Step-by-step debugging; traces do not need a browser | — |

Grafana chạy ẩn danh với quyền Admin (chỉ dùng local). Không mở cổng này ra mạng.

## 3. Tìm trace

Trong Grafana: **Explore** → datasource **Tempo**.

| Mục đích | TraceQL |
|---|---|
| Mọi trace của API | `{ resource.service.name = "hrm-api" }` |
| Requests slower than 500 ms | `{ resource.service.name = "hrm-api" && duration > 500ms }` |
| Server error requests | `{ resource.service.name = "hrm-api" && span.http.response.status_code >= 500 }` |
| Một endpoint | `{ resource.service.name = "hrm-api" && name = "POST /api/v1/onboarding/processes/{processId}/publish" }` |

Mỗi trace có span gốc là route HTTP và các span con của `HttpClient`, EF Core nếu được thu.

Tìm nhanh theo `traceId` từ phản hồi lỗi: dán giá trị vào ô Trace ID của Tempo.

## 4. Tìm log

Datasource **Loki**. Log từ `ILogger` đi qua OpenTelemetry, có `trace_id` và `span_id`:

| Mục đích | LogQL |
|---|---|
| Mọi log của API | `{service_name="hrm-api"}` |
| Lỗi | `{service_name="hrm-api"} \|= "Error"` |
| Một yêu cầu | `{service_name="hrm-api"} \|= "<traceId>"` |
| Log của một module | `{service_name="hrm-api"} \|= "HRM.Onboarding"` |

Bấm giá trị `trace_id` trong một dòng log để mở trace tương ứng trong Tempo (datasource Loki đã nối sẵn với Tempo bằng trường `TraceID`).

Không có email, họ tên, CCCD trong log (xem [security-pii.md](../backend/guide/security-pii.md)). Nếu thấy dữ liệu cá nhân trong log, báo lỗi và sửa nguồn ghi log.

## 5. Xem metric

Datasource **Prometheus**. Vài truy vấn để kiểm tra:

| Mục đích | PromQL |
|---|---|
| API còn sống | `up` |
| Số request theo giây | `sum(rate(http_server_request_duration_seconds_count[1m]))` |
| p95 latency | `histogram_quantile(0.95, sum by (le) (rate(http_server_request_duration_seconds_bucket[5m])))` |
| Metric PostgreSQL (receiver) | `{__name__=~"postgresql.*"}` (tên tuỳ phiên bản receiver; chưa kiểm chứng tên cụ thể) |
| Metric Redis (receiver) | `{__name__=~"redis.*"}` |

Tên metric HTTP theo quy ước OpenTelemetry. Nếu một tên không có kết quả, mở Explore và dùng `{__name__=~"http.*"}` hoặc `{__name__=~"postgresql.*"}` để tìm đúng tên.

Metric từ span của Tempo (service graph) được ghi vào Prometheus qua remote write.

## 6. Liên kết trace – log – metric

- Trace → log: trong màn trace của Tempo, chọn **Logs for this span** (datasource Loki). Tuỳ chọn này chỉ hiện khi datasource Tempo có cấu hình liên kết tới Loki; kiểm tra trong `observability/grafana/provisioning/datasources/datasources.yaml` nếu không thấy.
- Log → trace: bấm `trace_id` trong dòng log.
- Metric → trace: exemplar được bật (`--enable-feature=exemplar-storage`); bấm điểm exemplar trên biểu đồ.

## 7. Dashboard và cảnh báo

- Dashboard: thư mục `observability/grafana/provisioning/dashboards/json/` đang trống. Chưa có dashboard HRM.
- Cảnh báo: chưa cấu hình. Không có contact point, không có rule.

Khi thêm dashboard: tạo trong Grafana, xuất JSON, đặt vào thư mục trên và commit. Cấu hình provisioning đọc lại khi Grafana khởi động.

## 8. Khi không thấy dữ liệu

| Triệu chứng | Kiểm tra |
|---|---|
| Tempo trống | `docker logs hrm-observability-otel-collector-1` có `Exporting failed`? Biến `OTEL_EXPORTER_OTLP_ENDPOINT` của API có đúng không? |
| API không gửi | Profile đang chạy có `http-infra-otel`? Container có `OTEL_EXPORTER_OTLP_ENDPOINT=http://otel-collector:4317`? |
| Collector không lên | `docker compose -f observability/docker-compose.yml ps`; cổng 4317 có bị chiếm? |
| Log trống | Loki cần ít nhất một dòng log có nhãn; gọi API vài lần rồi thử lại |
| Receiver postgres/redis báo lỗi | Infra không chạy trên `hrm-net`; receiver bỏ qua được, không ảnh hưởng trace |
| Dữ liệu cũ biến mất | Volume observability đổi tên khi tách project (`hrm-observability_*`); dữ liệu telemetry cũ không được chuyển |

## 9. Quy tắc khi thêm telemetry

- Dùng `ActivitySource` và `Meter` với tên `HRM.<Module>` để ServiceDefaults thu được.
- Không đặt dữ liệu cá nhân vào tên span, nhãn metric hay thuộc tính span.
- Nhãn metric chỉ dùng giá trị có số lượng nhỏ, cố định (mã trạng thái, tên endpoint). Không dùng `ProcessId`.
- Log dùng `ILogger` với message template: `_logger.LogInformation("ProcessPublished {ProcessId}", id)`. Không nội suy chuỗi.
