# C3 — Component — HRM Backend API (phần Onboarding)

> **Purpose:** show how the backend is decomposed into components and their dependencies.

```mermaid
flowchart TB
    subgraph rt["HRM Backend API [Container]"]
        direction TB
        api["HTTP API<br/><i>[Component]</i><br/>Endpoints, validation, Problem Details"]
        identity["Identity & Access<br/><i>[Component]</i><br/>SSO, tài khoản tạm, vai trò, phạm vi dữ liệu"]
        planning["Onboarding Planning<br/><i>[Component]</i><br/>Mẫu, process, chặng, khác nhau theo người,<br/>checklist chuẩn bị, phát hành"]
        coord["Assignment & Outcomes<br/><i>[Component]</i><br/>Chỉ định, lịch rảnh, kết quả cần đạt"]
        ticket["Ticket Platform (M3)<br/><i>[Component]</i><br/>Ticket thực hiện, chấp nhận/từ chối, phân công"]
        clock["Due & Time Status<br/><i>[Component]</i><br/>Lịch làm việc, dueAt, timeStatus, nhắc"]
        docs["Case Documents<br/><i>[Component]</i><br/>Hồ sơ, giấy tờ, OCR, đối chiếu"]
        portal["New-hire Portal<br/><i>[Component]</i><br/>Việc của người mới, đồng ý dữ liệu"]
        comms["Messaging & Mail<br/><i>[Component]</i><br/>Thư, kênh theo dõi chung"]
        aigw["AI Gateway<br/><i>[Component]</i><br/>Che dữ liệu, gọi OCR/AI, lưu gợi ý"]
        ledger["Asset Ledger<br/><i>[Component]</i><br/>Sổ cấp phát (dùng chung Offboarding)"]
        audit["Audit Log<br/><i>[Component]</i>"]
        persistence["Persistence<br/><i>[Component]</i><br/>Repositories, transactions"]
    end

    web["Web Frontend<br/><i>[Container]</i>"]
    db[("Database<br/><i>[Container]</i>")]
    ext["OCR / AI"]

    web --> api
    api --> identity
    api --> planning
    api --> coord
    api --> ticket
    api --> docs
    api --> portal
    api --> comms
    planning --> clock
    coord --> clock
    ticket --> clock
    planning --> ticket
    coord --> ticket
    ticket --> ledger
    docs --> aigw
    planning --> aigw
    aigw --> ext
    planning & coord & ticket & docs & portal & comms & ledger & clock --> persistence
    planning -.->|"events"| audit
    coord -.->|"events"| audit
    ticket -.->|"events"| audit
    docs -.->|"events"| audit
    audit --> persistence
    persistence --> db

    style api fill:#1168bd,color:#fff
    style planning fill:#0b4f9e,color:#fff
    style coord fill:#0b4f9e,color:#fff
    style clock fill:#0b4f9e,color:#fff
```

## Component catalog

| Component | Owns | Does not own |
|---|---|---|
| HTTP API | Route, binding, validate định dạng, map lỗi Problem Details | Quy tắc nghiệp vụ |
| Identity & Access | Xác thực SSO / tài khoản tạm, vai trò, phạm vi Own/Team/Dept/All | Dữ liệu nghiệp vụ |
| Onboarding Planning | Mẫu, process, chặng, biến thể theo người, checklist chuẩn bị, kiểm tra phát hành (BR-ONB-16) | Vòng đời ticket |
| Assignment & Outcomes | Chỉ định phòng ban/người, lịch rảnh, kết quả cần đạt, ai được đánh done (BR-ONB-15) | Gửi email |
| Ticket Platform (M3) | Ticket thực hiện, chấp nhận/từ chối/phân công, hạn chấp nhận (BR-ONB-17) | Kế hoạch onboarding |
| Due & Time Status | Lịch ngày làm việc, `dueAt`, `timeStatus`, ngưỡng cấu hình, lịch nhắc (BR-ONB-03, 07, 20) | Nội dung thông báo |
| Case Documents | Hồ sơ người mới, giấy tờ, trường OCR, cờ, đối chiếu (BR-DOC-*) | Mô hình OCR |
| New-hire Portal | Góc nhìn của người mới, đồng ý dữ liệu, xác nhận | Dữ liệu người khác |
| Messaging & Mail | Mẫu thư, nháp, gửi khi người bấm, kênh chung / nội bộ | Quyết định gửi |
| AI Gateway | Che dữ liệu, gọi dịch vụ, lưu gợi ý chờ Áp dụng, log AI (NFR-AI-01) | Ghi dữ liệu nghiệp vụ |
| Asset Ledger | Sổ cấp phát theo người (đầu vào thu hồi ở Offboarding) | Kho tài sản |
| Audit Log | Bản ghi chỉ thêm | Log kỹ thuật |
| Persistence | Repository, transaction, optimistic concurrency | Quy tắc nghiệp vụ |

## Dependency Flow

HTTP API gọi Identity & Access trước, rồi gọi component nghiệp vụ. Component nghiệp vụ gọi Due & Time Status để tính hạn, gọi Ticket Platform để tạo/đổi ticket, phát sự kiện cho Audit Log, và chỉ chạm Database qua Persistence. AI Gateway chỉ trả gợi ý; ghi dữ liệu nghiệp vụ luôn đi qua component sở hữu khi người dùng bấm Áp dụng.

## Time status là component riêng

Trạng thái thời gian được dùng ở chặng, kết quả, việc chuẩn bị và ticket của cả Onboarding lẫn Offboarding. Gom về một component để một chỗ duy nhất định nghĩa lịch làm việc, ngưỡng "Sắp đến hạn" và quy tắc cuộn lên (ADR-006).

## Implementation mapping (ADR-002, 013, 014)

| Component | Project / folder | Ghi chú |
|---|---|---|
| HTTP API | `HRM.Api` (host, middleware, `ProblemDetails`), `Modules/Onboarding/Features/*/*Endpoint.cs` | Endpoint Minimal API mỏng, gọi `ISender` |
| Identity & Access | `HRM.Application/Identity`, `Platform/HRM.Platform.Infrastructure/Identity` | `ICurrentActor`, `AuthorizationBehavior`, bảng `sys_user_role` |
| Onboarding Planning | `Modules/Onboarding/Features (Processes)`, `Templates`, `Steps`, `Preparation` | Dùng engine `Shared/HRM.ProcessKernel` |
| Assignment & Outcomes | `Modules/Onboarding/Features (Assignment)`, `Outcomes` | |
| Ticket Platform (M3) | `HRM.TicketManagement` | Onboarding gọi qua `ITicketGateway` |
| Due & Time Status | `Shared/HRM.Platform.Abstractions/Time`, `HRM.Application/Scheduling` | `IWorkingCalendar`, `DueDateCalculator`, `TimeStatusCalculator` |
| Case Documents | `Modules/Onboarding/Features (Documents)` | |
| New-hire Portal | `Modules/Onboarding/Features (Portal)` | Phạm vi `Own` |
| Messaging & Mail | `Modules/Onboarding/Features (Tracking)`, `Mail`; outbox `Platform/HRM.Platform.Infrastructure/Messaging` | |
| AI Gateway | `Modules/Assistant`, `Platform/HRM.Platform.AI` | |
| Asset Ledger | `Modules/Assets/Domain` | Dùng chung Offboarding |
| Audit Log | `Platform/HRM.Platform.Persistence/AuditInterceptor` | Ghi ở `SaveChanges` |
| Persistence | `Platform/HRM.Platform.Persistence` (`HrmDbContext`), `Modules/Onboarding/Infrastructure/Persistence` (cấu hình `onb_*`) | |

Chi tiết: [07-folder-structure](../../07-folder-structure.md) · [C4 Level 4](04-code.md).

**Next:** [C4 — Code](04-code.md).
