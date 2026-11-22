# 6. Runtime View

## 6.1 Phát hành process (UC-ONB-13)

```mermaid
sequenceDiagram
    actor HR
    participant Web as Frontend
    participant API as HTTP API
    participant Plan as Onboarding Planning
    participant Tk as Ticket Platform
    participant Clk as Due & Time Status
    participant DB as Database
    HR->>Web: Bấm Phát hành
    Web->>API: POST /onboarding/processes/{id}/publish
    API->>Plan: publish(processId, user)
    Plan->>DB: đọc process, người mới, chặng
    alt Lỗi BR-ONB-16
        Plan-->>API: danh sách lỗi
        API-->>Web: 422 PUBLISH_VALIDATION_FAILED
    else Hợp lệ
        Plan->>Clk: tính dueAt mọi chặng, kết quả
        Plan->>Tk: gửi ticket còn lại (kèm bảng theo người)
        Plan->>DB: tạo hồ sơ từng người, status RUNNING (1 transaction)
        Plan-->>API: process
        API-->>Web: 200
    end
```

## 6.2 Người nhận chấp nhận / từ chối ticket (UC-ONB-14)

```mermaid
sequenceDiagram
    actor S as Support staff
    participant API as HTTP API
    participant Tk as Ticket Platform
    participant Asg as Assignment & Outcomes
    participant DB as Database
    S->>API: POST /tickets/{id}/decline {reason}
    API->>Tk: decline(ticketId, user, reason)
    Tk->>DB: ticket DECLINED, audit
    Tk->>Asg: sự kiện TicketDeclined
    Asg->>DB: chặng DECLINED ("Cần xử lý")
    Asg-->>S: 200
    Note over Asg: Thông báo HR qua Messaging & Mail
```

## 6.3 Tính trạng thái thời gian và nhắc (BR-ONB-07, 20)

```mermaid
sequenceDiagram
    participant W as Worker
    participant Clk as Due & Time Status
    participant DB as Database
    participant M as Messaging & Mail
    loop mỗi 5 phút
        W->>Clk: quét việc chưa xong có dueAt
        Clk->>DB: đọc dueAt, lịch nhắc đã gửi
        Clk-->>W: việc quá 24 giờ / 48 giờ / sát D0
        W->>M: nhắc người giữ / báo trưởng bộ phận / báo HR
        W->>DB: ghi lịch nhắc đã gửi (không gửi trùng)
    end
```

`timeStatus` trong phản hồi API được tính khi đọc từ `dueAt`, `completedAt` và đồng hồ máy chủ; không lưu cột trạng thái để tránh lệch.

## 6.4 OCR giấy tờ (UC-ONB-04)

```mermaid
sequenceDiagram
    actor NH as Người mới
    participant API as HTTP API
    participant Doc as Case Documents
    participant AI as AI Gateway
    participant FS as File Storage
    NH->>API: POST /portal/documents (multipart)
    API->>Doc: upload(caseId, file)
    Doc->>Doc: kiểm tra đồng ý (BR-DOC-01)
    Doc->>FS: lưu tệp mã hoá
    Doc->>AI: OCR (đã che trường nhạy cảm không cần)
    alt ≤ 15 giây
        AI-->>Doc: trường + độ tin cậy
        Doc-->>NH: 201, trường dưới ngưỡng để trống
    else Quá thời gian
        Doc-->>NH: 202, xử lý nền, báo khi xong
    end
```

## 6.5 Common Errors

| Situation | Expected result |
|---|---|
| Unauthenticated | `401` và về đăng nhập |
| Forbidden | `403`; không phụ thuộc nút bị ẩn |
| Invalid input | `400` với lỗi từng trường |
| Not found / ngoài phạm vi | `404` (không lộ sự tồn tại hồ sơ người khác) |
| Conflict (trùng, người bận, trạng thái đã đổi) | `409` |
| Vi phạm quy tắc nghiệp vụ (phát hành, đóng, ticket cấp phát) | `422` với danh sách lỗi |
