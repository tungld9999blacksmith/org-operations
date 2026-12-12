# Cấu trúc backend và quy ước API

## Mục tiêu

Backend HRM là **modular monolith** chạy trong một tiến trình `HRM.Api` (ADR-002, ADR-015). Mỗi module nghiệp vụ là một class library, và mỗi use case là một **vertical slice**. Ba nguyên tắc:

- **Vertical slice**: một `operationId` = một thư mục `Features/<UseCase>/` chứa command, validator, handler, endpoint.
- **Clean architecture trong module**: quy tắc phụ thuộc đi từ ngoài vào trong. Domain không biết HTTP, EF Core hay Redis.
- **Shared kernel tối thiểu**: `HRM.SharedKernel`, `HRM.ProcessKernel` và `HRM.Platform.Abstractions` chỉ chứa khối xây dựng chung, không chứa nghiệp vụ.

Quyết định gốc: [ADR-018](../../../onboarding/docs/architecture/arc42/09-architecture-decisions.md) và các ADR 014, 023–029. Bảng ADR đầy đủ ở [reference.md](reference.md).

## Cấu trúc thư mục

```text
hrm/src/
├── HRM.slnx
├── Directory.Build.props               # net10.0, nullable, InternalsVisibleTo cho test
├── Host/
│   ├── HRM.Api/                        # the only executable: Program.cs, Dockerfile, appsettings
│   ├── HRM.AppHost/                    # Aspire, development only
│   └── HRM.ServiceDefaults/            # OpenTelemetry, health, resilience
├── Shared/
│   ├── HRM.SharedKernel/               # Entity, AggregateRoot, Result, Error, ErrorCodes
│   ├── HRM.ProcessKernel/              # engine process chung Onboarding/Offboarding (ADR-009), TimeStatus
│   └── HRM.Platform.Abstractions/      # port: IClock, ICurrentUser, IUnitOfWork, IOutbox, IDistributedLock, IEndpoint...
├── Platform/
│   ├── HRM.Platform.Persistence/       # the single HrmDbContext, migrations, schema "hrm"
│   ├── HRM.Platform.Infrastructure/    # adapters: authentication, validation pipeline, Problem Details, Redis lock
│   └── HRM.Platform.AI/                # M.E.AI, Semantic Kernel, masking, vector store (xem ai-platform.md)
└── Modules/
    ├── Onboarding/                     # đã có 15 operation (sprint 2)
    ├── Offboarding/                    # khung, chưa có slice
    ├── TicketManagement/, Assets/, Organization/, IdentityAccess/
    ├── Notifications/, Assistant/, TeamsIntegration/, ComplianceInspection/
    └── (mỗi module có cùng bố cục bên dưới)
```

Bố cục của một module (ví dụ `Modules/Onboarding`):

```text
Modules/Onboarding/
├── Domain/                    # aggregates, child entities, enums, pure rules; Repositories/ (ports, internal)
├── Interfaces/                # the ONLY public part: API for other modules, configuration options, integration events
├── Common/                    # OnboardingAccess (permissions), ErrorMapping, Mappers/, Responses/, Bodies/, Validation/
├── Infrastructure/
│   └── Persistence/           # IEntityTypeConfiguration, ProcessRepository (implements the port)
├── Features/<UseCase>/        # Command, Validator, Handler, Endpoint (+ Response khi riêng)
└── OnboardingModule.cs        # AddOnboardingModule(), MapOnboardingEndpoints()
```

Ví dụ thực tế: [Modules/Onboarding](../../../src/Modules/Onboarding/) (15 slice, `Common/Responses/ProcessResponses.cs`, `Infrastructure/Persistence/ProcessRepository.cs`).

## Trách nhiệm của từng khu vực

| Thư mục | Chứa gì | Không được chứa |
|---|---|---|
| `Domain` | Aggregate (`OnboardingProcess`), child entities, enums, business rules, repository port (`IProcessRepository`) | EF Core, HTTP, DTO, configuration |
| `Interfaces` | Interfaces for other modules, integration records, `OnboardingOptions` | `internal` types of Domain |
| `Common` | Domain → response mapper, `Result` → HTTP mapping, permission helpers, shared validators | Business logic used by only one slice |
| `Infrastructure` | `IEntityTypeConfiguration`, repositories, adapters implementing ports | Used directly from `Features` |
| `Features/<UseCase>` | One command/query, validator, handler, endpoint | Calls other slices |

## Quy tắc phụ thuộc

| Thư mục | Được phụ thuộc |
|---|---|
| `Domain` | `HRM.SharedKernel`, `HRM.ProcessKernel` (Onboarding, Offboarding only) |
| `Interfaces` | `Domain`, `HRM.SharedKernel`, `HRM.Platform.Abstractions` |
| `Common` | `Domain`, `Interfaces` |
| `Infrastructure` | `Domain`, `Common`, `HRM.Platform.Persistence` |
| `Features` | `Domain`, `Common`, `Interfaces`, `HRM.Platform.Abstractions` — **không** `Infrastructure` hay `HRM.Platform.Persistence` |
| Other modules | Only the `Interfaces` of this module |
| `HRM.Api` | Only calls `Add<Module>Module()` and `Map<Module>Endpoints()` |

Hiện chưa có công cụ kiểm tự động. Project `HRM.ArchitectureTests` đã có nhưng chưa có test và chưa thêm NetArchTest (xem [testing.md](testing.md)).

## Luồng một request

```text
HTTP ──► IEndpoint.Map (Features/<UseCase>/<UseCase>Endpoint.cs)
           │  đọc route/body, dựng Command, gọi ISender
           ▼
        MediatR pipeline
           │  ValidationBehavior: chạy mọi FluentValidation, lỗi → ValidationException
           ▼
        Handler.Handle
           │  kiểm quyền (ICurrentUser) → tải aggregate qua port → gọi method của aggregate
           │  → IUnitOfWork.SaveChangesAsync → trả Result<T>
           ▼
        Result.ToHttpResult()  (Common/ResultHttpExtensions.cs)
           ├─ thành công → 200 / 201 / 204 (JSON)
           └─ thất bại  → Problem Details (errorCode, violations/errors, traceId)

Ngoại lệ không bắt trong handler → HrmExceptionHandler (Platform/HRM.Platform.Infrastructure/Errors)
   ValidationException → 400 · ConcurrencyException → 409 · BadHttpRequest → 400 · khác → 500 (không lộ chi tiết)
```

Rules:

- **Endpoint không chứa nghiệp vụ**: chỉ map HTTP → command và `Result` → HTTP.
- **Handler không dùng EF Core, `DbContext` hay kiểu HTTP**. Handler chỉ nói chuyện với port trong `Domain/Repositories` và `IUnitOfWork`.
- **Nghiệp vụ nằm trong aggregate**. Handler kiểm quyền, tải dữ liệu, gọi aggregate, lưu.
- **Validation tách khỏi domain**: định dạng (độ dài, enum, email) ở FluentValidation; quy tắc trạng thái (chỉ sửa khi Nháp, D0 phải sau hôm nay) ở aggregate.

## Đặt tên

| Type | Convention | Example |
|---|---|---|
| Slice | `Features/<OperationId PascalCase>/` | `Features/PublishProcess/` |
| Request | `<OperationId>Command` hoặc `<OperationId>Query` | `PublishProcessCommand` |
| Endpoint | `<OperationId>Endpoint : IEndpoint`, `.WithName("<operationId>")` | `PublishProcessEndpoint` |
| Body HTTP | `<Schema>Body` trong `Common/Bodies` | `CreateProcessBody`, `PersonWriteBody` |
| Table | module prefix, snake_case | `onb_process`, `ofb_leaver` |
| Route | `/api/v1` + path trong openapi | `/api/v1/onboarding/processes/{processId}` |

`operationId` lấy từ [openapi.yaml](../../../onboarding/docs/api/openapi.yaml). Tên đó giữ ổn định vì frontend và tài liệu tham chiếu nó.

## Định dạng dữ liệu trên API

| Nội dung | Quy ước | Cơ chế |
|---|---|---|
| Enum trong JSON | Tên API `SNAKE_UPPER`: `BATCH`, `NEW_HIRE`, `DONE_ON_TIME` | `JsonStringEnumConverter(JsonNamingPolicy.SnakeCaseUpper)` đăng ký trong `Program.cs` |
| Enum trong DB | Tên C# `PascalCase`: `Draft`, `Running`, `Batch` | `HasConversion<string>()`; check constraint viết theo cùng tên (xem [database.md](database.md)) |
| Ngày | `YYYY-MM-DD` (`DateOnly`) | mặc định của STJ |
| Thời điểm | ISO 8601 UTC (`DateTimeOffset`) | lưu `timestamptz` |
| Giờ trong ngày | chuỗi `HH:mm` | `TimeParser` (STJ không đọc `TimeOnly` kiểu `11:00`) |
| Trạng thái thời gian | `ON_TRACK`, `DUE_SOON`, `OVERDUE`, `DONE_ON_TIME`, `DONE_LATE` | tính khi đọc bằng `TimeStatusCalculator` (ADR-006), không lưu |

## Lỗi

Mã lỗi chỉ lấy từ `ErrorCodes` (`Shared/HRM.SharedKernel/ErrorCodes.cs`), đồng bộ với `onboarding/docs/api/README.md`. Không thêm mã mới khi chưa cập nhật tài liệu.

| `errorCode` | HTTP | Khi nào |
|---|---|---|
| `VALIDATION_FAILED` | 400 | Data in the wrong format or breaking a field rule (`errors` by field name) |
| `AUTH_INVALID_CREDENTIALS` | 401 | Authentication missing or wrong |
| `ACCESS_DENIED` | 403 | Signed in, but the role is not enough |
| `RESOURCE_NOT_FOUND` | 404 | Does not exist or is out of scope |
| `BUSINESS_CONFLICT` | 409 | Wrong status, or `version` is stale |
| `CASE_ALREADY_OPEN` | 409 | The new hire already has an open case in another process (BR-ONB-01) |
| `PUBLISH_VALIDATION_FAILED` | 422 | Not eligible for publishing (BR-ONB-16), with `violations[]` |
| `INTERNAL_SERVER_ERROR` | 500 | Unexpected error; full log on the server |

Ví dụ `422`:

```json
{
  "type": "https://hrm.example/problems/business-rule",
  "title": "Process not eligible for publishing",
  "status": 422,
  "detail": "Chặng \"Nhận máy tính\" chưa có địa điểm.",
  "errorCode": "PUBLISH_VALIDATION_FAILED",
  "traceId": "00-83804babb140d0680b952d5716da27b4-c7fd6d0c58ab8015-01",
  "violations": [
    { "rule": "BR-ONB-16", "target": "step:1", "message": "Chặng \"Nhận máy tính\" chưa có địa điểm." }
  ]
}
```

Ví dụ `400` với lỗi theo trường:

```json
{
  "errorCode": "VALIDATION_FAILED",
  "status": 400,
  "errors": { "Name": ["Nhập tên process."], "People[0].Email": ["Email không đúng định dạng."] }
}
```

Quy tắc khi viết lỗi:

- Thông điệp tiếng Việt, nói việc cần làm: "Chọn ngày kết thúc sau ngày bắt đầu."
- `traceId` lấy từ `Activity.Current` hoặc `HttpContext.TraceIdentifier`. Khi báo lỗi cho người dùng, gửi kèm `traceId` để tra log.
- Không trả stack trace hoặc nội dung exception cho client ở lỗi 500.

## Phân quyền

- `ICurrentUser.UserId` lấy từ claim `NameIdentifier`. `IsInRole` đọc claim `role`.
- Vai trò Onboarding: `ONB_HR` (đọc và ghi), `ONB_HR_ADMIN` (chỉ đọc). Kiểm tra trong handler qua `OnboardingAccess.CanManage` và `CanView`.
- Khi không có quyền, trả `ACCESS_DENIED` (403). Người ngoài phạm vi dữ liệu trả `RESOURCE_NOT_FOUND` (404) để không lộ sự tồn tại.
- Vai trò lấy từ CSDL HRM, không từ IdP (ADR-016). Phần này chờ module IdentityAccess (sprint 1). Hiện claim do JWT hoặc header giả lập cung cấp.

## Tranh chấp đồng thời

Aggregate gốc có cột `version` làm khoá lạc quan (ADR-013):

- Mỗi lần ghi, aggregate tăng `Version` (hàm `Touch`).
- Client gửi `version` đã đọc. Handler so với `process.Version` và trả `BUSINESS_CONFLICT` khi lệch.
- Nếu hai giao dịch cùng ghi, EF Core ném `DbUpdateConcurrencyException`. `HrmDbContext` đổi thành `ConcurrencyException`, và `HrmExceptionHandler` trả 409.

## Cách thêm một use case

Ví dụ: thêm operation `getProcessSummary` (chỉ là ví dụ).

1. **Đọc hợp đồng** trong `openapi.yaml`: path, method, request, response, `x-roles`, mã lỗi.
2. **Domain**: nếu cần rule mới, thêm method vào aggregate trả `Result`. Không đưa DTO vào Domain.
3. **Port**: nếu cần truy vấn mới, thêm method vào `Domain/Repositories/I<Aggregate>Repository.cs`, cài đặt trong `Infrastructure/Persistence`.
4. **Slice**: tạo `Features/GetProcessSummary/` với:
   - `GetProcessSummaryQuery.cs`: `internal sealed record GetProcessSummaryQuery(long ProcessId) : IQuery<ProcessSummaryResponse>;`
   - `GetProcessSummaryValidator.cs`: `AbstractValidator<GetProcessSummaryQuery>`.
   - `GetProcessSummaryHandler.cs`: kiểm quyền, tải, gọi domain, trả `Result`.
   - `GetProcessSummaryEndpoint.cs`: `IEndpoint`, `MapGet(...).WithName("getProcessSummary").RequireAuthorization()`.
5. **Response và mapper**: dùng lại `Common/Responses` nếu đã có. Thêm mapper vào `Common/Mappers` khi hai slice trở lên dùng.
6. **Đăng ký**: không cần làm gì thêm nếu `MediatR`, `AddValidatorsFromAssembly` và `MapEndpointsFromAssembly` đã quét assembly module.
7. **Test**: unit test cho aggregate trong `Tests/HRM.UnitTests/<Module>/`. Thử endpoint theo [testing-onboarding-api.md](testing-onboarding-api.md).
8. **Tài liệu**: cập nhật bảng operation trong `onboarding/docs/api/README.md` (phần "Implementation status") và [RUNNING_LOCAL_BACKEND.MD](../../../src/RUNNING_LOCAL_BACKEND.MD) mục 8.

Ràng buộc slice:

- Slice không gọi slice khác. Logic dùng chung từ hai slice trở lên chuyển vào `Domain`, `Common` hoặc sau một port.
- Hiệu ứng phụ (email, thông báo) đi qua outbox trong cùng transaction (ADR-026, chưa triển khai; xem [outbox.md](outbox.md)).
- Không dùng `DateTime.Now` hay `DateTime.UtcNow` trong Domain và handler. Lấy thời gian từ `IClock` (NFR-TIME-01).

## Những điểm chưa hoàn chỉnh

- `templateId`, `notes`, `phone`, `note` trong openapi chưa được lưu; body bỏ qua các trường này.
- `busyAssignees`, `acceptedTickets`, `totalTickets` luôn rỗng hoặc bằng 0 đến khi có module ticket và lịch rảnh.
- Quyền "người được giao tự cập nhật việc chuẩn bị" chưa có; hiện chỉ HR.
- Chi tiết đầy đủ ở [RUNNING_LOCAL_BACKEND.MD](../../../src/RUNNING_LOCAL_BACKEND.MD) mục 8.
