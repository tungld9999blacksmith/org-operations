# C3 — Component — HRM Backend API (phần Offboarding)

> **Purpose:** show how the backend is decomposed into components and their dependencies.

```mermaid
flowchart TB
    subgraph rt["HRM Backend API [Container]"]
        direction TB
        api["HTTP API<br/><i>[Component]</i>"]
        identity["Identity & Access<br/><i>[Component]</i><br/>vai trò, phạm vi"]
        privacy["Privacy Filter<br/><i>[Component]</i><br/>ẩn công nợ, quyết toán, exit interview"]
        resign["Resignation<br/><i>[Component]</i><br/>đơn, LWD sớm nhất, duyệt, rút đơn"]
        planning["Offboarding Planning<br/><i>[Component]</i><br/>hồ sơ theo LWD, chặng, checklist, phát hành, đóng"]
        coord["Assignment & Outcomes<br/><i>[Component — dùng chung Onboarding]</i>"]
        handover["Handover<br/><i>[Component]</i><br/>hạng mục, người nhận, buổi chuyển giao"]
        recovery["Recovery<br/><i>[Component]</i><br/>trả tài sản, khoá tài khoản, chuyển tiếp email"]
        settle["Clearance & Settlement<br/><i>[Component]</i><br/>clearance, đầu vào quyết toán, giấy tờ"]
        exit["Exit Interview<br/><i>[Component]</i>"]
        ticket["Ticket Platform (M3)"]
        clock["Due & Time Status<br/><i>[dùng chung]</i>"]
        ledger["Asset Ledger<br/><i>[dùng chung]</i>"]
        aigw["AI Gateway<br/><i>[dùng chung]</i>"]
        audit["Audit Log"]
        persistence["Persistence"]
    end

    web["Web Frontend"]
    db[("Database")]

    web --> api
    api --> identity
    api --> privacy
    api --> resign & planning & coord & handover & recovery & settle & exit
    resign --> planning
    planning --> ledger
    planning --> ticket
    coord --> ticket
    recovery --> ledger
    recovery --> ticket
    planning & coord & recovery & settle --> clock
    settle --> aigw
    handover --> aigw
    resign & planning & coord & handover & recovery & settle & exit & ledger & clock --> persistence
    planning -.->|"events"| audit
    recovery -.->|"events"| audit
    settle -.->|"events"| audit
    audit --> persistence
    persistence --> db

    style api fill:#1168bd,color:#fff
    style planning fill:#0b4f9e,color:#fff
    style recovery fill:#0b4f9e,color:#fff
    style settle fill:#0b4f9e,color:#fff
    style privacy fill:#0b4f9e,color:#fff
```

## Component catalog

| Component | Owns | Does not own |
|---|---|---|
| Resignation | Đơn, lý do, LWD sớm nhất (BR-OFB-01, 02), duyệt theo bước, rút đơn | Hồ sơ offboarding |
| Offboarding Planning | Hồ sơ một/nhiều người, chặng theo LWD, checklist, kiểm tra phát hành (BR-OFB-19), đóng (BR-OFB-15) | Vòng đời ticket |
| Assignment & Outcomes | Như Onboarding: chỉ định, kết quả cần đạt (BR-OFB-18) | — |
| Handover | Hạng mục, trạng thái xác nhận, buổi chuyển giao, xác nhận của quản lý | Nội dung dự án (D-OFB-04) |
| Recovery | Hạng mục thu hồi từ Sổ cấp phát, tình trạng, lịch khoá tài khoản (BR-OFB-06, 07) | Hệ thống IT đích |
| Clearance & Settlement | Clearance (BR-OFB-08), đầu vào quyết toán, số do code tính (BR-OFB-12, 13), giấy tờ | Tính lương |
| Exit Interview | Câu trả lời, báo cáo ẩn danh (BR-OFB-16) | — |
| Privacy Filter | Bỏ trường công nợ, quyết toán, exit interview, kênh nội bộ khỏi phản hồi theo vai trò | Quyết định nghiệp vụ |
| Dùng chung | Due & Time Status, Ticket M3, Asset Ledger, AI Gateway, Audit, Persistence — xem [C3 Onboarding](../../../../onboarding/docs/architecture/c4/03-component.md) | |

## Dependency Flow

HTTP API → Identity & Access → component nghiệp vụ → Persistence. Phản hồi đọc đi qua Privacy Filter trước khi trả. Đổi LWD đi qua Offboarding Planning, gọi Due & Time Status tính lại mọi hạn và gọi Recovery dời lịch khoá tài khoản trong cùng transaction.

## Privacy Filter là component riêng

Màn tiến độ chung, tin nhắn và thông báo trộn dữ liệu của nhiều bên. Lọc ở một chỗ duy nhất tránh rò công nợ, quyết toán, exit interview qua một endpoint bị quên (NFR-SEC-02).

## Implementation mapping (ADR-002, 013, 014)

| Component | Project / folder |
|---|---|
| Resignation | `Modules/Offboarding/Features (Resignations)` |
| Offboarding Planning | `Modules/Offboarding/Features (Cases)`, `Steps`, `Preparation` (engine `Shared/HRM.ProcessKernel`) |
| Assignment & Outcomes | `Modules/Offboarding/Features (Outcomes)` + engine dùng chung |
| Handover | `Modules/Offboarding/Features (Handover)` |
| Recovery | `Modules/Offboarding/Features (Recovery)` |
| Clearance & Settlement | `Modules/Offboarding/Features (Clearance)`, `Settlement`, `Documents`; xuất Payroll `Modules/Offboarding/Infrastructure/Payroll` (`IPayrollExport`) |
| Exit Interview | `Modules/Offboarding/Features (ExitInterviews)` |
| Privacy Filter | `Modules/Offboarding/Common/Privacy` (`IPrivacyFilter`, `PrivacyBehavior`) |
| Dùng chung | `Shared/HRM.SharedKernel`, `Shared/HRM.ProcessKernel`, `Shared/HRM.Platform.Abstractions`, `Platform/*`, `Modules/TicketManagement`, `Modules/Assets` (Interfaces) |

Chi tiết: [07-folder-structure](../../07-folder-structure.md) · [C4 Level 4](04-code.md).

**Next:** [C4 — Code](04-code.md).
