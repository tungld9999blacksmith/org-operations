# Job nền trong tiến trình API (BackgroundService)

HRM không có worker riêng. Job nền chạy là `BackgroundService` trong cùng tiến trình `HRM.Api` (ADR-015, ADR-027). Tài liệu này thay thế bài Celery của EV Care. HRM không dùng Celery.

> Trạng thái: chưa có job nào. `Modules/*/Jobs/` chưa tồn tại. Khoá phân tán đã có (`IDistributedLock`). Outbox dispatcher là job đầu tiên sẽ viết (xem [outbox.md](outbox.md)).

## 1. Vì sao trong cùng tiến trình

- Một gói triển khai cho một người vận hành (ADR-015). Thêm worker là thêm một thứ để vận hành.
- Job gọi nghiệp vụ qua `ISender`, cùng pipeline và cùng transaction như endpoint. Không có đường tắt vào Domain.
- Nhiều bản API chạy song song (scale-out) thì khoá Redis đảm bảo chỉ một bản chạy mỗi job.

## 2. Cấu trúc một job

Job nằm trong `Modules/<M>/Jobs/` và chỉ gửi command. Ví dụ dưới đây là mẫu thiết kế (`RecomputeTimeStatusCommand` chưa tồn tại):

```csharp
internal sealed class StatusTransitionJob(IServiceScopeFactory scopes, IDistributedLock locks, ILogger<StatusTransitionJob> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromMinutes(5));
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            await using var lease = await locks.TryAcquireAsync("onb:status-transition", TimeSpan.FromMinutes(4), stoppingToken);
            if (lease is null) continue;                     // instance khác đang giữ khoá

            using var scope = scopes.CreateScope();
            var sender = scope.ServiceProvider.GetRequiredService<ISender>();
            var result = await sender.Send(new RecomputeTimeStatusCommand(), stoppingToken);
            if (result.IsFailure)
                logger.LogWarning("RecomputeTimeStatus failed: {ErrorCode}", result.ErrorCode);
        }
    }
}
```

Đăng ký trong `OnboardingModule.AddOnboardingModule` bằng `services.AddHostedService<StatusTransitionJob>()`.

Quy tắc:

- **Job không chứa nghiệp vụ.** Mọi quyết định nằm trong handler của một command. Job chỉ quyết định khi nào chạy.
- **Mỗi lần chạy tạo scope mới.** `DbContext` và `ISender` là scoped; dùng chung scope giữa các vòng lặp là nguồn rò rỉ và lỗi kết nối.
- **Khoá có thời hạn.** `TryAcquireAsync(key, expiry)` đặt TTL trên khoá, nên tiến trình chết giữa chừng không giữ khoá vĩnh viễn. Thời hạn phải dài hơn thời gian chạy tối đa của một lượt.
- **Idempotent.** Job có thể chạy lại sau khi lỗi giữa chừng. Command phải chạy đúng khi lặp lại.
- **Dừng sạch.** Truyền `stoppingToken` vào mọi lời gọi `await` để `docker stop` và Visual Studio dừng nhanh.

## 3. Khoá phân tán

`RedisDistributedLock` (`Platform/HRM.Platform.Infrastructure/Locking/`) dùng `SET NX` với TTL. Khoá trong Redis có tiền tố `hrm:lock:`. Khoá trả về `null` khi đã có người giữ. Không trả lỗi.

Không dùng khoá để thay cho ràng buộc trong DB. Ví dụ: chống hai người phát hành cùng một process dựa vào cột `version` và khoá lạc quan, không dựa vào khoá Redis.

## 4. Job dự kiến

| Job | Nhiệm vụ | Nguồn yêu cầu | Trạng thái |
|---|---|---|---|
| Outbox dispatcher | Đọc `shared_outbox_message` và gọi handler | ADR-026, [outbox.md](outbox.md) | Chưa viết |
| Tính lại trạng thái thời gian | Đánh dấu quá hạn, sắp đến hạn (nếu lưu) | BR-ONB-07, BR-ONB-20 | Hiện trạng thái tính khi đọc (`TimeStatusCalculator`), không cần job |
| Nhắc việc | Nhắc người giữ sau 24 giờ, báo trưởng bộ phận sau 48 giờ; báo HR khi còn dưới 2 ngày làm việc trước D0 | BR-ONB-07 (cấu hình) | Chưa có yêu cầu chi tiết trong spec |
| Chuyển trạng thái sau ngày làm việc cuối | Đóng hồ sơ offboarding | ADR-015 | Sprint sau |
| Dọn dữ liệu hết thời hạn lưu | Ẩn danh hoá hồ sơ ứng viên không nhận việc | BR-DOC-12, Q-07 | Chờ quyết định |

Tài liệu thiết kế: [Data model, mục hạn và trạng thái thời gian](../../../onboarding/docs/05-data-model.md).

## 5. Quan sát

- Mỗi lượt chạy là một `Activity` nên có trong trace. Đặt tên nguồn theo `HRM.<Module>` (ví dụ `HRM.Onboarding.Jobs`).
- Log lượt chạy: thời điểm, số bản ghi, thời gian, mã lỗi. Không ghi email, họ tên hay CCCD.
- Khi job lỗi liên tục, cảnh báo cần có ngưỡng. Hiện chưa có cảnh báo trong Grafana (xem [../../observability/observability-usage.md](../../observability/observability-usage.md)).

## 6. Khi chạy thử local

- Job chạy cùng API, nên khi debug trong Visual Studio 2026 breakpoint trong job vẫn dừng được.
- Để tránh job làm nhiễu lúc debug handler, đặt điều kiện trong `AddOnboardingModule` theo cấu hình (ví dụ `Jobs:Enabled = false`). Cấu hình này chưa có.
- Với khoá Redis, chạy hai bản API cùng lúc để kiểm tra chỉ một bản giữ khoá.
