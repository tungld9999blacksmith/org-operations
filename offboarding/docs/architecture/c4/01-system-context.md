# C1 — System Context

> **Purpose:** show who uses HRM · Offboarding and what the system is responsible for, without implementation technology.

```mermaid
flowchart LR
    hr(["👤 HR / HRBP"])
    lv(["👤 Người nghỉ"])
    mg(["👤 Quản lý / Approver"])
    rc(["👤 Người nhận bàn giao"])
    bo(["👤 C&B · IT · Hành chính · An ninh · Kế toán · L&D"])

    subgraph boundary[" "]
        sys["HRM · Offboarding<br/><i>[Software System]</i><br/>Đơn nghỉ, LWD, kế hoạch theo chặng, bàn giao,<br/>thu hồi, clearance, đầu vào quyết toán, đóng hồ sơ"]
    end

    sso["SSO công ty<br/><i>[Software System]</i>"]
    mail["Email / Teams<br/><i>[Software System]</i>"]
    payroll["Payroll<br/><i>[Software System]</i>"]
    ai["Dịch vụ AI<br/><i>[Software System]</i>"]
    proj["Hệ thống dự án (Jira, Confluence…)<br/><i>[Software System]</i>"]

    hr -- "lập hồ sơ, điều phối, đóng" --> sys
    lv -- "gửi đơn, bàn giao, trả tài sản" --> sys
    mg -- "duyệt, chỉ định người nhận, xác nhận" --> sys
    rc -- "xác nhận hạng mục" --> sys
    bo -- "thu hồi, khoá, clearance, quyết toán" --> sys
    sys -- "xác thực" --> sso
    sys -- "thông báo (khi người bấm gửi), nhắc" --> mail
    sys -- "đầu vào quyết toán (file V1; API chờ D-OFB-05)" --> payroll
    sys -- "văn bản đã che dữ liệu" --> ai
    rc -. "xác minh nội dung bàn giao (D-OFB-04)" .-> proj

    style sys fill:#1168bd,color:#fff
    style sso fill:#999,color:#fff
    style mail fill:#999,color:#fff
    style payroll fill:#999,color:#fff
    style ai fill:#999,color:#fff
    style proj fill:#999,color:#fff
```

## System Boundary

HRM · Offboarding chịu trách nhiệm về đơn nghỉ việc và LWD, hồ sơ offboarding (chặng, phụ trách, kết quả cần đạt, hạn, trạng thái thời gian), bàn giao có xác nhận, thu hồi tài sản (cập nhật Sổ cấp phát dùng chung với Onboarding), lịch khoá tài khoản, clearance, đầu vào quyết toán, giấy tờ, exit interview và audit.

Outside V1 scope: tính lương, nộp hồ sơ BHXH, kỷ luật sa thải, khoá tài khoản tự động trên hệ thống IT, chữ ký số; nội dung bàn giao dự án nếu D-OFB-04 được chốt.

## Users and Primary Permissions

| Person | Primary permissions |
|---|---|
| HR / HRBP | Mọi thao tác trên hồ sơ; exit interview; giấy tờ; đóng hồ sơ |
| Người nghỉ | Đơn, bàn giao, việc, giấy tờ, quyết toán của mình |
| Quản lý / Approver | Duyệt theo bước; chỉ định người nhận; xác nhận bàn giao hoàn tất |
| Người nhận bàn giao | Hạng mục được giao cho mình |
| Back-office, C&B | Ticket của mình / phòng; clearance; đầu vào quyết toán (C&B) |

**Next:** [C2 — Container](02-container.md).

**Sources of truth:** `docs/01-scope.md`, `docs/03-use-cases.md`.
