# 3. Context and Scope

## 3.1 Business context — C4 Level 1

```mermaid
flowchart LR
    hr(["HR / HRBP"])
    lv(["Người nghỉ"])
    mg(["Quản lý / Approver"])
    rc(["Người nhận"])
    bo(["Back-office, C&B"])
    sys["HRM · Offboarding<br/><i>[Software System]</i>"]
    payroll["Payroll<br/><i>[External]</i>"]
    mail["Email / Teams<br/><i>[External]</i>"]
    sso["SSO<br/><i>[External]</i>"]
    hr --> sys
    lv --> sys
    mg --> sys
    rc --> sys
    bo --> sys
    sys -.-> payroll
    sys -.-> mail
    sys -.-> sso
    style sys fill:#1168bd,color:#fff
    style payroll fill:#999,color:#fff
    style mail fill:#999,color:#fff
    style sso fill:#999,color:#fff
```

Chi tiết: [C1 — System Context](../c4/01-system-context.md).

## 3.2 Business Scope

| Inside HRM · Offboarding | Outside V1 scope |
|---|---|
| Đơn nghỉ, LWD, duyệt, rút đơn | Kỷ luật sa thải (chỉ nhận kết quả) |
| Hồ sơ theo LWD, chặng, ticket, kết quả cần đạt | Tính lương, trợ cấp thôi việc |
| Bàn giao có xác nhận | Nội dung dự án (nếu D-OFB-04 chốt) |
| Thu hồi theo Sổ cấp phát, lịch khoá tài khoản | Khoá tự động trên hệ thống IT |
| Clearance, đầu vào quyết toán, giấy tờ | Nộp BHXH lên cơ quan bảo hiểm |
| Exit interview ẩn danh | Đánh giá "có tuyển lại không" (Q-12) |

## 3.3 Business interfaces

| Actor | Input | Output |
|---|---|---|
| Người nghỉ | Đơn, danh mục bàn giao, exit interview | LWD sớm nhất, việc cần làm, giấy tờ, quyết toán của mình |
| Quản lý / Approver | Quyết định duyệt, người nhận, xác nhận hoàn tất | Bối cảnh đơn, trạng thái bàn giao |
| Người nhận | Xác nhận / hỏi lại / trả lại | Hạng mục, buổi chuyển giao |
| Back-office | Tình trạng tài sản, khoá tài khoản, clearance | Ticket có giờ theo LWD |
| C&B | Kiểm tra, gửi đầu vào quyết toán | Bảng gom sẵn, có nguồn |
| Payroll | — | File đầu vào quyết toán (V1) |

## 3.4 Technical context

Như Onboarding: HTTPS REST/JSON, OIDC, TLS tới database, URL ký ngắn hạn tới object storage, SMTP/Graph cho thông báo. Thêm: xuất file quyết toán tới Payroll (SFTP hoặc thư mục chia sẻ — OPEN).

## 3.5 Status boundary

Chỉ có prototype HTML tĩnh. Tích hợp Payroll, SSO, email là thiết kế mục tiêu.
