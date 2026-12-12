# Tham chiếu công nghệ: dự án EV Care (P-146)

> Trạng thái: **Tài liệu tham chiếu — không triển khai code.** Mục đích là ghi lại cách dự án `ev-care/P-146` dựng hạ tầng và viết code, để HRM tham khảo khi chốt ADR-026…030. P-146 viết bằng Python; các cách làm được đối chiếu sang .NET trong mục 9.
>
> Nguồn đã đọc: `P-146/ARCHITECTURE.md`, `P-146/docs/architecture.md`, `P-146/docs/technology/*.md`, `P-146/backend/guide/{outbox,redis,data-access,api}.md`.

## 1. Tổng quan dự án tham chiếu

EV Care là nền tảng chăm sóc xe điện cho chủ xe và chủ xưởng. Kiến trúc là **modular monolith**: một ứng dụng FastAPI chia module theo nghiệp vụ, cùng worker Celery và beat chạy tác vụ nền. Chưa tách microservice.

| Lớp | Công nghệ (đã xác minh trong repo) |
|---|---|
| Frontend | React 19, Vite 8, Tailwind 4, TypeScript |
| Backend API | FastAPI, SQLModel, Pydantic Settings |
| Dữ liệu | PostgreSQL (Supabase), Alembic, pgvector, checkpoint LangGraph |
| Cache, lock, rate limit, pub/sub | Redis 7 (toolkit tự viết trong `src/infrastructure/redis/`) |
| Tác vụ nền | Celery worker + beat, broker/backend Redis (DB 0/1) |
| AI | LangGraph agent, định tuyến LLM theo giai đoạn, fallback |
| Quan sát | OpenTelemetry, OTel Collector, Grafana Cloud, LangSmith |
| Lưu tệp | Supabase Storage (signed URL) |
| Vector | Qdrant Cloud (RAG), ChromaDB tuỳ chọn |
| Xác thực | Firebase Auth (người dùng), OAuth2 client_credentials + private_key_jwt (OEM) |

## 2. Phân lớp và quy tắc phụ thuộc

Nguồn: `backend/guide/api.md`, `docs/architecture.md` mục 4.1.

```text
route -> service -> ports
                       ^
                       |
infrastructure --------+
```

| File trong module | Trách nhiệm |
|---|---|
| `domain.py` | Entity, value object, enum, quy tắc thuần. **Không import** FastAPI, session DB, Redis, SDK ngoài |
| `models.py` (schemas) | Request/response schema, validation, serialization |
| `ports.py` | Interface tới hệ thống ngoài và repository |
| `service.py` | Orchestration một use case; gọi domain và port; không tạo client DB, Redis hay SDK |
| `route.py` | Khai báo HTTP, dependency, status code; không đặt quy tắc nghiệp vụ |
| `dependencies.py` | Khởi tạo service, inject dependency |
| `errors.py` | Exception riêng của module |

Quy tắc đáng chú ý:
- Không import repository của module này vào module khác; dùng service hoặc port.
- Không tạo `utility.py` mặc định. Hàm chỉ dùng trong một module đặt gần nơi dùng; hàm dùng chung đặt trong `common/` có phạm vi rõ.
- Agent tool không truy cập DB trực tiếp: mỗi tool dựng đúng service mà endpoint HTTP dùng, nên quy tắc chỉ có một nơi.
- Cấu hình tập trung trong `config.py` (Pydantic Settings, đọc `.env`).

**Liên hệ với HRM:** cấu trúc này tương ứng với ADR-023…028 (module có Domain, Interfaces, Common, Infrastructure, Features). Khác biệt: P-146 không có khái niệm SharedKernel và không có Mapper tách riêng.

## 3. Transactional outbox

Nguồn: `backend/guide/outbox.md`, `docs/technology/README.md`, `docs/architecture.md` mục 5.10.

### 3.1 Thiết kế

- Event được ghi vào bảng `outbox_event` **trong cùng transaction** với dữ liệu nghiệp vụ (`publish(session, event)` không commit).
- Sau commit, một wakeup đánh thức `outbox.dispatch`; Celery beat quét mỗi 10 giây làm lưới an toàn.
- Dispatcher claim một event bằng `FOR UPDATE SKIP LOCKED`, đặt `lease`, commit, rồi gọi handler đăng ký theo `event_type`.
- Kết quả: `succeeded`; lỗi thường → `pending` với backoff luỹ thừa và jitter; `PermanentError` hoặc hết lượt → `dead`; `RetryableError(retry_after)` → `pending` theo thời gian chỉ định.
- Bảo đảm **at-least-once**. Handler phải idempotent; khoá chống trùng là `ctx.event_id` hoặc `dedup_key`.

### 3.2 Quy tắc đặt tên và payload

- `event_type` duy nhất, không đổi sau khi đã có dữ liệu.
- Payload chỉ chứa id và dữ liệu tối thiểu; handler tự đọc lại dữ liệu mới nhất từ DB.
- Không đưa số điện thoại, email, VIN hay nội dung chat vào payload.
- Đổi cấu trúc payload thì tăng `schema_version` và viết `upcast`. Event có version mới hơn code hiện tại được retry tới khi worker được deploy bản mới.

### 3.3 Vận hành

- `last_error` chỉ lưu tên lớp lỗi, không lưu message (tránh PII và credential).
- Event `dead` được giữ; có lệnh `requeue_dead(event_id)` sau khi sửa nguyên nhân.
- `outbox.purge` lúc 03:30 xoá event `succeeded` cũ hơn `OUTBOX_RETENTION_DAYS` (mặc định 7).
- Log có `outbox.event.succeeded|retry|dead|lease_lost` kèm `event_id`, `event_type`, `attempt`.
- Span `outbox.handle` mang `outbox.producer_trace_id` để nối về request đã publish.

### 3.4 Cấu hình mặc định (tham khảo cho HRM)

| Biến | Mặc định | Ý nghĩa |
|---|---|---|
| dispatch interval | 10 giây | Chu kỳ quét của beat |
| batch size | 50 | Event tối đa mỗi lần dispatch |
| handler timeout | 30 giây | Timeout mặc định |
| lease | 120 giây | Phải lớn hơn timeout của handler |
| max attempts | 10 | Số lần thử |
| backoff | base 5 giây, max 3600 giây, jitter 50–100% | Chờ `base × 2^(n-1)` |
| retention | 7 ngày | Giữ `succeeded` |

### 3.5 Hiện trạng đáng lưu ý

Hạ tầng, test và hướng dẫn đã xong, nhưng danh sách handler module (`OUTBOX_HANDLER_MODULES`) còn rỗng: **chưa có luồng nghiệp vụ nào publish event**. Đây là bài học: hạ tầng xong trước không có nghĩa là đã được dùng. HRM nên gắn outbox với các use case cụ thể ngay khi làm.

## 4. Redis toolkit

Nguồn: `backend/guide/redis.md`. Toolkit là một facade tổng, toàn bộ async, chỉ một package được import thư viện `redis`.

| Thành phần | Nội dung |
|---|---|
| Cache | Năm chiến lược: `cache_aside`, `read_through`, `write_through`, `write_around`, `write_back` (buffer trong Redis). Decorator cho repository với `ttl_jitter` (chống avalanche), `cache_none` (chống penetration), `stampede_lock` (chống breakdown) |
| Distributed lock | Acquire nhiều key trong một Lua script (all-or-nothing, không deadlock do thứ tự); token ngẫu nhiên; **fencing token** tăng dần để chặn ghi muộn ở DB; `auto_renew` gia hạn TTL; không re-entrant |
| Pub/Sub | Topic có kiểu; fire-and-forget: subscriber offline mất message. Tài liệu ghi rõ: cần đảm bảo xử lý thì dùng queue |
| Queue | Redis Streams + consumer group; at-least-once; reclaim khi worker chết; retry/nack có delay; dead-letter sau `max_attempts` |
| Khác | Bloom filter, sorted set, GEO (tìm xưởng gần vị trí) |

**Nguyên tắc** (`docs/architecture.md`): PostgreSQL là nguồn chuẩn; Redis chỉ là phụ trợ. Pub/sub, cache, GEO lỗi không làm mất dữ liệu; tìm kiếm quay về quét DB; client đồng bộ lại qua REST.

**Liên hệ với HRM:** tương ứng ADR-021 (Redis) và ADR-030 (pub/sub). Điểm cần học: fencing token cho khoá, quy định pub/sub không phải kênh bảo đảm giao nhận.

## 5. Truy cập dữ liệu (data access)

Nguồn: `backend/guide/data-access.md`.

- Repository chung `SQLModelRepository[Model, Id]` với CRUD, tìm kiếm theo filter và ba kiểu phân trang (offset, keyset, cursor).
- Filter là value object; tên cột được kiểm với model trước khi sinh SQL.
- **Repository không bao giờ commit.** Service sở hữu transaction và commit một lần cho mỗi unit of work.
- Khoá chính luôn được nối vào sort như tie-breaker.

**Liên hệ với HRM:** tương ứng ADR-029 (một use case, một transaction, mở và commit ở pipeline). Điểm khác: HRM có `TransactionBehavior` trong MediatR; P-146 để service tự quản lý.

## 6. Tác vụ nền (background job)

Nguồn: `docs/technology/celery-background-jobs.md`.

| Nhóm | Ví dụ |
|---|---|
| OEM | Đồng bộ toàn bộ xe và từng xe, retry 30 → 120 → 600 giây |
| Nhắc bảo dưỡng | Gửi lúc 08:00, dispatch đến hạn, retry email |
| Lịch hẹn | Huỷ lịch chưa xác nhận, nhắc lịch |
| CRM | Gửi hỏi thăm đến hạn, đóng hỏi thăm hết hạn |
| Outbox | `outbox.dispatch`, `outbox.purge` |

Quy tắc tài liệu nêu:
- Task có side effect dùng `acks_late=True` và `max_retries` hữu hạn.
- Task phải **idempotent**; chỉ chạy **một** beat để tránh gửi trùng.
- Việc phụ gắn với thay đổi nghiệp vụ và không được mất thì dùng outbox, không enqueue trực tiếp sau commit.
- `FAIL_FAST_PUBLISH`: ép retry ngắn khi enqueue từ request, để Redis chết không làm request treo.

**Liên hệ với HRM:** tương ứng ADR-027. HRM chọn `BackgroundService` thay vì Celery vì chỉ có .NET và một tiến trình.

## 7. Quan sát và AI (tham khảo, không ảnh hưởng V1 HRM)

- **OpenTelemetry**: API và worker xuất OTLP tới OTel Collector; collector lọc, che và chuyển sang Grafana Cloud (Tempo, Prometheus, Loki). Trace LLM đầy đủ gửi LangSmith. Đối chiếu HRM: ADR-020.
- **Che PII**: log, trace và output agent đi qua bộ che PII trước khi xuất. Đối chiếu HRM: ADR-007 (che dữ liệu trước AI).
- **Định tuyến LLM**: chọn model theo giai đoạn (điều phối, viết lại câu hỏi, RAG, duyệt tool), fallback chỉ trước token đầu.
- **Prompt có phiên bản**: prompt là file `.txt` trong code, có lock sinh tự động và test bắt quên tăng version.
- **Xác thực OEM**: OAuth2 client_credentials với private_key_jwt; webhook ký JWT gắn body, chống replay.

## 8. Bài học và hiện trạng

1. Hạ tầng xong không có nghĩa là đã được dùng (outbox chưa có handler). HRM cần gắn outbox với use case đầu tiên ngay.
2. Tài liệu từng công nghệ (`docs/technology/`) giúp người mới vào nhanh. HRM có thể dùng cùng cách, nhưng cần ghi trạng thái thật (đã nối, chưa nối).
3. Repository không commit và service sở hữu transaction là mẫu rõ ràng; HRM đã chọn cùng hướng qua ADR-029.
4. Ranh giới theo thư mục (`domain`, `ports`, `service`, `route`) được ghi là quy tắc, chưa có kiểm tra tự động trong repo. HRM đã đặt `HRM.ArchitectureTests` vào kế hoạch (xem `discussions/architecture-enforcement.md`).

## 9. Ánh xạ sang HRM (.NET)

| Thành phần P-146 | Tương đương HRM | Ghi chú |
|---|---|---|
| `outbox_event` + dispatcher | `shared_outbox_message` + `OutboxDispatcher` (BackgroundService) | ADR-026 |
| `SKIP LOCKED` + lease | Cùng cách với PostgreSQL và EF Core (`FromSqlRaw`) | Giữ nguyên |
| `OutboxHandler`, registry | `IOutboxHandler<TEvent>` với DI | Một handler cho mỗi `event_type` |
| Celery beat | `BackgroundService` + `IJob` | ADR-027 |
| Redis lock fencing | `IDistributedLock` (StackExchange.Redis) | Cân nhắc fencing token cho ghi DB |
| Redis pub/sub | Kênh realtime sau outbox | ADR-030 |
| Repository không commit | `IUnitOfWork` mở ở pipeline | ADR-029 |
| `domain.py` thuần | `Domain/` không tham chiếu EF Core | ADR-028 |
| `models.py` (schema) | Request và Response DTO | Mapper trong `Common/Mappers/` (ADR-028) |
| `ports.py` | `Interfaces/` (cross-module) và `HRM.Platform.Abstractions` (hạ tầng) | ADR-023, ADR-024 |
| Prompt có version | Chưa có trong HRM V1 | Áp dụng khi triển khai AI (ADR-019) |
