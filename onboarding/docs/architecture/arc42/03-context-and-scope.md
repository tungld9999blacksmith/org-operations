# 3. Context and Scope

## 3.1 Business context — C4 Level 1

```mermaid
flowchart LR
    hr(["HR Onboarding / HR Admin"])
    nh(["Người mới"])
    mg(["Quản lý / Buddy"])
    so(["Support staff / lead"])
    sys["HRM · Onboarding<br/><i>[Software System]</i>"]
    sso["SSO<br/><i>[External]</i>"]
    mail["Email / Teams<br/><i>[External]</i>"]
    ehire["eHiring<br/><i>[External]</i>"]
    ai["OCR / AI<br/><i>[External]</i>"]
    hr --> sys
    nh --> sys
    mg --> sys
    so --> sys
    sys -.-> sso
    sys -.-> mail
    ehire -.-> sys
    sys -.-> ai
    style sys fill:#1168bd,color:#fff
    style sso fill:#999,color:#fff
    style mail fill:#999,color:#fff
    style ehire fill:#999,color:#fff
    style ai fill:#999,color:#fff
```

Chi tiết: [C1 — System Context](../c4/01-system-context.md).

## 3.2 Business Scope

| Inside HRM · Onboarding | Outside V1 scope |
|---|---|
| Mẫu, process, chặng, khác nhau theo người, checklist chuẩn bị | Offer, tuyển dụng |
| Chỉ định, ticket thực hiện, kết quả cần đạt, Sổ cấp phát | Kho tài sản, cấp quyền IT tự động |
| Hạn, trạng thái thời gian, nhắc, leo thang | Đọc lịch Outlook/Teams |
| Cổng người mới, giấy tờ, OCR, đối chiếu | Kiểm tra lý lịch, chữ ký số |
| Thư (người bấm gửi), theo dõi chung | Nội dung khoá học, đánh giá thử việc |

## 3.3 Business interfaces

| Actor | Input | Output |
|---|---|---|
| HR Onboarding | Process, chặng, chỉ định, ticket, thư | Bảng theo dõi, trạng thái thời gian, tài liệu đã export |
| HR Admin | Xác nhận trường, chấp nhận, đối chiếu | Hồ sơ đã chấp nhận, giá trị OCR gốc và cuối |
| Người mới | Đồng ý dữ liệu, giấy tờ, xác nhận | Việc cần làm, lịch, thông tin ngày đầu |
| Support staff / lead | Chấp nhận/từ chối, phân công, done, mã tài sản | Ticket có mô tả, bảng theo người, hạn |
| eHiring (V1: file) | Dữ liệu offer | — |
| Email / Teams | — | Thư, thông báo, nhắc |

## 3.4 Technical context

Trình duyệt ↔ Backend API: HTTPS, REST/JSON, token OIDC từ SSO (nhân viên) hoặc tài khoản tạm (người mới). Backend ↔ Database: kết nối TLS trong mạng nội bộ. Backend ↔ File Storage: HTTPS, URL ký ngắn hạn. Backend/Worker ↔ Email/Teams: SMTP hoặc Microsoft Graph. Backend ↔ OCR/AI: HTTPS qua AI Gateway sau khi che dữ liệu. eHiring: nhập file ở V1, điểm nối API sau (NFR-INT-01).

## 3.5 Status boundary

Chỉ có prototype HTML tĩnh. Mọi tích hợp, xác thực, lưu trữ là thiết kế mục tiêu.
