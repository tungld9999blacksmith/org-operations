# Redis trong HRM

Tài liệu này thay thế bộ tiện ích Redis của EV Care (cache strategies, write-back, bloom filter, geo). HRM chỉ dùng một phần rất nhỏ và chủ đích: **cache phản hồi, khoá phân tán, pub/sub sau commit**. Redis không bao giờ là nguồn sự thật (ADR-030).

> Trạng thái: đã đăng ký kết nối (`AddRedisDistributedCache("redis")`) và có `RedisDistributedLock`. Chưa có caller nào dùng khoá hoặc cache.

## 1. Vai trò

| Task | How | Decision |
|---|---|---|
| Cache phản hồi model AI, embedding | `IDistributedCache` (qua `UseDistributedCache` của M.E.AI) | ADR-019, ADR-021 |
| Khoá job nền để chỉ một bản API chạy | `IDistributedLock` | ADR-015, ADR-021 |
| Push realtime events to clients | Pub/sub, published **only after** the outbox has committed | ADR-030 |
| Cache đọc ngắn hạn | `IDistributedCache` | ADR-021 |

Không dùng Redis để: lưu trạng thái nghiệp vụ, làm hàng đợi công việc không mất, lưu session người dùng, hay chống phát hành trùng (dùng khoá lạc quan trong PostgreSQL).

## 2. Configuration

| Nơi | Giá trị |
|---|---|
| `Program.cs` | `builder.AddRedisDistributedCache("redis")` (Aspire component; key `ConnectionStrings:redis`) |
| Docker compose infra | `redis:8.10.3`, AOF bật, cổng `127.0.0.1:6379` |
| Chạy API bằng dotnet | `ConnectionStrings__redis=localhost:6379` (profile `http-infra`) |
| AppHost (Aspire) | `builder.AddRedis("redis").WithImageTag("8.10.3").WithRedisInsight()` |
| Giao diện | RedisInsight: http://localhost:5540, thêm connection host `redis`, port `6379` (trong compose) |

Tên `redis` là khoá chung giữa AppHost, compose và code. Đổi tên ở một nơi thì phải đổi ở mọi nơi.

## 3. Khoá phân tán

`IDistributedLock` (`Shared/HRM.Platform.Abstractions/Locking/`):

```csharp
await using var lease = await locks.TryAcquireAsync("onb:status-transition", TimeSpan.FromMinutes(4), ct);
if (lease is null)
{
    return;                  // đang có instance khác giữ khoá
}
// ... việc cần độc quyền
```

Cài đặt `RedisDistributedLock` (`Platform/HRM.Platform.Infrastructure/Locking/RedisDistributedLock.cs`):

- Khoá là `hrm:lock:<key>`, giá trị là GUID ngẫu nhiên.
- `LockTakeAsync(key, token, expiry)` đặt TTL, nên khoá tự hết hạn nếu tiến trình chết.
- Giải phóng bằng `LockReleaseAsync` chỉ khi giá trị còn khớp token, nên một bản không xoá khoá của bản khác.

Rules:

- Thời hạn khoá dài hơn thời gian chạy tối đa của công việc. Nếu công việc chạy lâu hơn, khoá hết hạn và bản khác có thể chạy song song.
- Khoá là cơ chế điều phối, không phải ràng buộc dữ liệu. Ràng buộc dữ liệu nằm trong PostgreSQL (unique, khoá lạc quan).

## 4. Cache

Chưa có cache nghiệp vụ. Khi cần, dùng `IDistributedCache` với:

- khoá có tiền tố module và định danh: `onb:process:{id}`;
- TTL rõ ràng, không để vô hạn;
- xoá khoá trong cùng luồng ghi dữ liệu, hoặc để TTL ngắn; không cache trạng thái thời gian (phải tính từ đồng hồ máy chủ, ADR-006);
- không cache dữ liệu cá nhân nếu không cần thiết; khi cache, ghi nhận trong [security-pii.md](security-pii.md).

## 5. Pub/sub

Chưa triển khai. Quy tắc khi thêm:

- Phát sự kiện realtime **sau** khi outbox đã commit (ADR-030). Không phát trước khi dữ liệu được lưu, vì người nhận có thể đọc một trạng thái chưa tồn tại.
- Payload chỉ có id và dữ liệu tối thiểu, như outbox ([outbox.md](outbox.md)).
- Redis mất tin nhắn khi không có người nghe. Đừng dựa vào pub/sub để giao việc không được mất; đó là việc của outbox.

## 6. Kiểm tra

```powershell
docker exec hrm-infra-redis-1 redis-cli ping                 # PONG
docker exec hrm-infra-redis-1 redis-cli --scan --pattern "hrm:lock:*"
```

Không có khoá nào khi không có job đang chạy. Khoá còn sót lại sau khi tiến trình dừng sẽ hết hạn theo TTL.

## 7. Liên quan

- [database.md](database.md): nguồn sự thật.
- [background-jobs.md](background-jobs.md): cách dùng khoá trong job.
- [../RUN_LOCAL_DEBUG_INFRA.md](../../RUN_LOCAL_DEBUG_INFRA.md): khởi động Redis cục bộ.
