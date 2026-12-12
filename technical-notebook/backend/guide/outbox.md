# Transactional outbox

> Trạng thái: **đã thiết kế, chưa triển khai.** `IOutbox` có trong `HRM.Platform.Abstractions`, nhưng chưa có cài đặt, chưa có bảng `shared_outbox_message`, chưa có dispatcher. Sprint 1 sẽ làm (xem [src/README.md](../../../src/README.md) mục 7). Tài liệu này mô tả thiết kế đã chốt để code theo đúng.

Dùng khi một thay đổi nghiệp vụ cần kéo theo việc phụ (gửi email, thông báo, gọi dịch vụ ngoài, đồng bộ sang module khác) mà:

- việc phụ **không được mất** khi tiến trình chết hoặc dịch vụ ngoài lỗi;
- request **không phải chờ** việc phụ hoàn thành.

Quyết định: [ADR-026](../../../onboarding/docs/architecture/arc42/09-architecture-decisions.md). Bảng: `shared_outbox_message` trong [data model](../../../onboarding/docs/05-data-model.md).

## 1. Luồng

```text
Request ──┬─ ghi dữ liệu nghiệp vụ (cùng DbContext)
          └─ IOutbox.Add(event)                     ← ghi cùng transaction
             IUnitOfWork.SaveChangesAsync()          ← dữ liệu và outbox cùng lưu hoặc cùng huỷ

Dispatcher (BackgroundService, mục 3 của background-jobs.md)
   lặp:
     claim 1 bản ghi PENDING đến hạn: SELECT … FOR UPDATE SKIP LOCKED, đặt lease_until
     tra handler theo event_type → gọi handler(event)
     thành công → SUCCEEDED
     lỗi         → PENDING, attempts + 1, next_attempt_at theo backoff
     quá số lần  → DEAD
```

Hai bản dispatcher chạy song song vẫn an toàn nhờ `SKIP LOCKED`. Event xử lý theo thứ tự claim trong từng lượt.

## 2. Bảng `shared_outbox_message`

Theo data model:

| Cột | Ý nghĩa |
|---|---|
| `id` | khoá |
| `event_type` | unique event name, for example `process.published` |
| `aggregate_type`, `aggregate_id` | origin (for lookup) |
| `payload` | `jsonb`, contains only ids and minimal data |
| `dedup_key` | unique, prevents writing the same event twice |
| `status` | `PENDING`, `SUCCEEDED`, `DEAD` |
| `attempts`, `next_attempt_at`, `lease_until` | control retries |
| `last_error_type` | type of the last error; sensitive content is not recorded |
| `created_at`, `processed_at`, `trace_id` | time and trace link |

Ghi chú: danh sách `status` ở đây viết hoa theo data model. Khi viết EF configuration, giữ cùng quy ước với các enum khác trong DB (tên C#, xem [database.md](database.md)) nếu chọn enum C#; hoặc ghi rõ quy ước này trong migration.

## 3. Viết event

Event là record chỉ chứa id và dữ liệu tối thiểu. Handler đọc lại dữ liệu mới nhất từ DB.

```csharp
public sealed record ProcessPublished(long ProcessId, int PeopleCount) : IIntegrationEvent
{
    public Guid Id { get; } = Guid.NewGuid();
    public DateTimeOffset OccurredAt { get; } = DateTimeOffset.UtcNow;   // thực tế lấy từ IClock
}
```

Quy tắc payload:

- **Không** đưa email, số điện thoại, CCCD, tên người mới hay nội dung tài liệu vào payload (xem [security-pii.md](security-pii.md)).
- Đổi cấu trúc payload thì thêm `schema_version`. Worker gặp event có version mới hơn code của nó phải thử lại tới khi được cập nhật.
- Event dùng để nối module, không dùng để gọi ngược. Module khác vẫn đi qua `Interfaces` khi cần kết quả ngay (ADR-025).

## 4. Publish trong handler

```csharp
// Features/PublishProcess/PublishProcessHandler.cs (thiết kế)
var result = process.Publish(schedule, currentUser.UserId, now);
if (result.IsFailure) return OnboardingErrors.Forward<ProcessDetailResponse>(result);

outbox.Add(new ProcessPublished(process.Id, process.ActivePeople.Count));
await unitOfWork.SaveChangesAsync(cancellationToken);   // dữ liệu và event cùng lưu
```

`IOutbox.Add` chỉ thêm bản ghi vào `DbContext` (không gọi mạng). Nếu `SaveChangesAsync` lỗi, cả hai đều không được ghi.

## 5. Handler

Mỗi event có đúng một handler. Cần nhiều phản ứng cho một sự việc thì phát nhiều event, hoặc để một handler gọi lần lượt các bước idempotent.

Rules:

- **Idempotent.** Outbox bảo đảm *at-least-once*: worker chết sau khi gửi nhưng trước khi đánh dấu xong, event chạy lại. Dùng `event.Id` làm khoá chống trùng khi gọi dịch vụ ngoài, hoặc kiểm tra trạng thái trong DB trước khi làm.
- **Tách lỗi tạm và lỗi vĩnh viễn.** Lỗi tạm (mạng, rate limit): ném lỗi để dispatcher retry với backoff. Lỗi vĩnh viễn (aggregate không còn tồn tại): đánh dấu `DEAD` ngay.
- **Không mở transaction lớn.** Handler đọc, gọi dịch vụ ngoài, rồi ghi kết quả trong transaction ngắn.

## 6. Retry và dead-letter

| Scenario | Outcome |
|---|---|
| Handler hoàn thành | `SUCCEEDED` |
| Lỗi tạm | `PENDING`, lần sau sau backoff lũy thừa |
| Lỗi vĩnh viễn | `DEAD` ngay |
| Quá số lần tối đa | `DEAD` |

Bản ghi `DEAD` không tự chạy lại. Xem và xử lý bằng tay: sửa dữ liệu nguồn, rồi chuyển lại `PENDING` sau khi xác nhận handler đã idempotent.

## 7. Thứ tự và giới hạn

- Không đảm bảo thứ tự toàn cục. Nếu hai event cùng một aggregate phải theo thứ tự, handler kiểm tra version của aggregate trước khi áp dụng.
- Lease: bản ghi đang được claim có `lease_until`. Quá hạn thì bản ghi được claim lại. Thời hạn lease phải dài hơn thời gian xử lý tối đa.

## 8. Khi debug local

- Hiện không có dispatcher nên event nằm nguyên ở `PENDING`. Đây là đúng, không phải lỗi.
- Khi có dispatcher, nối trace: `trace_id` trong bảng cho phép mở trace trên Grafana từ bản ghi outbox ([observability](../../observability/observability-usage.md)).
- Test handler như một đơn vị: gọi trực tiếp với một event dựng sẵn, không cần outbox. Xem [testing.md](testing.md).
