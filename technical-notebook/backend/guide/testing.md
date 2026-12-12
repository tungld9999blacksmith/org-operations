# Test backend: xUnit, tích hợp và kiến trúc

Tài liệu này thay thế bài pytest của EV Care. HRM dùng **xUnit 2.9.3** với `Microsoft.NET.Test.Sdk` (ADR-017).

## 1. Ba project test

| Project | Kiểm gì | Trạng thái |
|---|---|---|
| `Tests/HRM.UnitTests` | Aggregates, deadline rules, handlers with fake ports | 16 tests (Onboarding) |
| `Tests/HRM.IntegrationTests` | Endpoints + real PostgreSQL (Testcontainers) | Only the csproj exists, no tests yet; `Testcontainers.PostgreSql` and `Microsoft.AspNetCore.Mvc.Testing` not added yet |
| `Tests/HRM.ArchitectureTests` | Dependency rules for modules, folders, slices (NetArchTest) | Only the csproj exists; `NetArchTest.Rules` not added yet |

Danh sách package chưa thêm nằm trong [src/README.md](../../../src/README.md) mục 7.

Cấu hình chung trong `Directory.Build.props`:

- `net10.0`, `Nullable` và `ImplicitUsings` bật;
- `InternalsVisibleTo` cho ba project test, nên test truy cập được type `internal` của module.

## 2. Chạy

From `hrm/src`:

```powershell
dotnet test Tests\HRM.UnitTests                             # toàn bộ unit test
dotnet test Tests\HRM.UnitTests --filter "FullyQualifiedName~Onboarding"
dotnet test Tests\HRM.UnitTests --filter "FullyQualifiedName~OnboardingProcessTests.Publish"
dotnet test Tests\HRM.UnitTests --logger "console;verbosity=detailed"
```

Trong Visual Studio 2026: **Test Explorer** (Ctrl+E, T) hiển thị và chạy từng test; đặt breakpoint trong test rồi chọn **Debug Test**.

Kết quả hiện tại: `Passed! - Failed: 0, Passed: 16`.

## 3. Cấu trúc một file test

Test domain không cần container, không cần DB, không cần đồng hồ hệ thống. Dùng giá trị cố định:

```csharp
namespace HRM.UnitTests.Onboarding;

public class OnboardingProcessTests
{
    private static readonly WorkSchedule Schedule = WorkSchedule.From(new OnboardingOptions());
    private static readonly DateOnly Today = new(2026, 11, 23);
    private static readonly DateOnly Start = new(2026, 12, 1);
    private static readonly DateTimeOffset Now = new(2026, 11, 23, 2, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Publish_moves_to_running_opens_one_case_per_person_and_sets_due_dates()
    {
        var process = NewDraft();
        process.AddPeople([Person("Nguyễn Hoàng Nam", "nam@example.vn")], 7, Now);
        process.AddStep(Step("Nhận máy tính"), Schedule, 7, Now);

        var result = process.Publish(Schedule, 7, Now);

        Assert.True(result.IsSuccess);
        Assert.Equal(ProcessStatus.Running, process.Status);
        Assert.Equal(1, process.Cases.Count);
    }
}
```

Rules:

- **Thời gian cố định.** Không dùng `DateTime.Now` hay `DateTimeOffset.UtcNow` trong test. Truyền `now` như tham số, như `OnboardingProcess` đã làm.
- **Tên test mô tả hành vi**: `Method_điều_kiện_kết_quả` hoặc câu tiếng Anh như các test hiện có. Tên có thể dài.
- **Một khẳng định nghiệp vụ mỗi test.** Nếu cần kiểm nhiều thuộc tính của một kết quả, dùng nhiều `Assert` cho cùng một hành vi.
- **Dữ liệu hư cấu**: tên người, email `@example.vn`. Xem [security-pii.md](security-pii.md).
- **Kiểm `Result`, không kiểm exception** cho lỗi nghiệp vụ. Aggregate trả `Result`; test kiểm `IsFailure`, `ErrorCode` và `Errors.Single().Target`.

Mẫu test theo tên: `DueDateAndTimeStatusTests` kiểm `DueDateCalculator` và `TimeStatusCalculator` độc lập với aggregate.

## 4. Test handler

Handler nhận port qua constructor. Với unit test, dùng fake in-memory cho `IProcessRepository`, `IUnitOfWork`, `ICurrentUser`, `IClock`. Chưa có helper dùng chung; khi viết test handler đầu tiên, đặt fake trong `Tests/HRM.UnitTests/Fakes/`.

```csharp
var handler = new PublishProcessHandler(repo, uow, new FakeCurrentUser(userId: 7, roles: "ONB_HR"), new FixedClock(Now), Schedule);
var result = await handler.Handle(new PublishProcessCommand(1), default);
Assert.Equal(ErrorCodes.PublishValidationFailed, result.ErrorCode);
```

Chưa có test handler nào trong repo.

## 5. Test tích hợp (chưa có)

Mục tiêu khi viết:

- `WebApplicationFactory<Program>` (`Program` đã `public partial`) chạy API trong bộ nhớ.
- PostgreSQL thật qua Testcontainers (image `postgres:18.7`), áp migration trước mỗi lớp test.
- Header giả lập để đóng vai người dùng.
- Kiểm: status code, `errorCode`, và trạng thái trong DB sau mỗi thao tác.

Trước khi viết, cân nhắc: Testcontainers cần Docker Desktop đang chạy. Dùng `Collection` để chia sẻ container giữa các lớp test, tránh khởi động lặp.

## 6. Test kiến trúc (chưa có)

Mục tiêu theo [api.md](api.md) mục "Quy tắc phụ thuộc":

- `Features` không phụ thuộc `Infrastructure` hay `HRM.Platform.Persistence`.
- Module khác chỉ phụ thuộc `Interfaces` của module này.
- Type ngoài `Interfaces` là `internal`.
- Slice không tham chiếu slice khác.

Viết bằng NetArchTest.Rules (thêm package), mỗi luật một test.

## 7. Khi thêm test

- Test đặt cạnh module: `Tests/HRM.UnitTests/<Module>/`.
- Không dùng thư viện mock nếu fake đơn giản là đủ. Tránh nhiều tầng mock lồng nhau khó đọc.
- Test chạy nhanh (dưới một giây cho unit test). Test chậm thuộc `IntegrationTests`.
- Không để test phụ thuộc thứ tự chạy.

## 8. Lỗi thường gặp

| Symptom | Cause | How to handle |
|---|---|---|
| `CS0122: ... is inaccessible due to its protection level` | The test accesses an internal type without `InternalsVisibleTo` | Check that `Directory.Build.props` includes `HRM.UnitTests` |
| `Assert.Equal` off by one hour | Comparing `DateTimeOffset` values in different time zones | Write the expected value in UTC (`TimeSpan.Zero`) |
| Test pass trên máy này, fail trên máy khác | Phụ thuộc giờ hệ thống hoặc múi giờ | Dùng `IClock` và thời gian cố định |
| `dotnet test` reports no project found | Run from the wrong folder | Run from `hrm/src` |
