# C1 — System Context

> **Purpose:** show who uses HRM · Onboarding and what the system is responsible for, without implementation technology.

```mermaid
flowchart LR
    hr(["👤 HR Onboarding"])
    adm(["👤 HR Admin"])
    nh(["👤 Người mới"])
    mg(["👤 Quản lý / Buddy"])
    so(["👤 IT · Hành chính · An ninh · C&B · L&D"])

    subgraph boundary[" "]
        sys["HRM · Onboarding<br/><i>[Software System]</i><br/>Lập kế hoạch theo chặng, giao việc qua ticket,<br/>theo dõi hạn, nhận và kiểm tra hồ sơ người mới"]
    end

    sso["SSO công ty<br/><i>[Software System]</i>"]
    mail["Email / Teams<br/><i>[Software System]</i>"]
    ehire["eHiring<br/><i>[Software System]</i>"]
    ai["Dịch vụ OCR / AI<br/><i>[Software System]</i>"]
    lms["LMS / Training Course Studio<br/><i>[Software System]</i>"]

    hr -- "lập, phát hành process, chỉ định, theo dõi" --> sys
    adm -- "kiểm tra giấy tờ, đối chiếu bản gốc" --> sys
    nh -- "xem việc, nộp hồ sơ, xác nhận" --> sys
    mg -- "kế hoạch hội nhập, đánh done" --> sys
    so -- "nhận ticket, đánh done, ghi mã tài sản" --> sys
    sys -- "xác thực nhân viên" --> sso
    sys -- "gửi thư, thông báo (khi người bấm gửi)" --> mail
    ehire -. "dữ liệu offer (file ở V1)" .-> sys
    sys -- "ảnh giấy tờ đã che, văn bản cần soạn" --> ai
    sys -. "danh sách buổi, bài thu hoạch (sau V1)" .-> lms

    style sys fill:#1168bd,color:#fff
    style sso fill:#999,color:#fff
    style mail fill:#999,color:#fff
    style ehire fill:#999,color:#fff
    style ai fill:#999,color:#fff
    style lms fill:#999,color:#fff
```

## System Boundary

HRM · Onboarding chịu trách nhiệm về process onboarding (chặng, phụ trách, kết quả cần đạt, hạn và trạng thái thời gian), hồ sơ người mới, giấy tờ và kết quả OCR đã xác nhận, ticket thực hiện (qua nền tảng ticket M3 trong cùng hệ thống HRM), Sổ cấp phát và audit log.

Outside V1 scope: tuyển dụng và offer, cấp quyền tự động trên hệ thống IT, quản lý kho tài sản, đọc lịch Outlook/Teams, chữ ký số pháp lý, nội dung khoá học, đánh giá thử việc.

## Users and Primary Permissions

| Person | Primary permissions |
|---|---|
| HR Onboarding | Mọi thao tác trên process, ticket, thư; mở lại kết quả; đóng hồ sơ |
| HR Admin | Xác nhận trường định danh, chấp nhận giấy tờ, đối chiếu bản gốc |
| Người mới | Dữ liệu của chính mình trên cổng; xác nhận việc giao cho người mới |
| Quản lý / Buddy | Người mới của team / người được kèm; kế hoạch hội nhập; kết quả được giao |
| Support staff / lead | Ticket của mình / của phòng; kết quả được giao; không xem giấy tờ cá nhân |

**Next:** [C2 — Container](02-container.md).

**Sources of truth:** `docs/01-scope.md`, `docs/03-use-cases.md`.
