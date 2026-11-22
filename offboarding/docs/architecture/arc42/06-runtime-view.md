# 6. Runtime View

## 6.1 Gửi đơn và tính LWD sớm nhất (UC-OFB-01)

```mermaid
sequenceDiagram
    actor L as Người nghỉ
    participant API as HTTP API
    participant R as Resignation
    participant Clk as Due & Time Status
    participant Tk as Ticket M3
    L->>API: GET /resignations/earliest-lwd?desiredDate=
    API->>R: tính theo loại hợp đồng (BR-OFB-01, 02)
    R->>Clk: cộng ngày / ngày làm việc
    R-->>L: earliestLwd, noticeDays
    L->>API: POST /resignations
    API->>R: tạo đơn
    alt desiredDate < earliestLwd và không có thoả thuận
        R-->>L: 422 NOTICE_PERIOD_NOT_MET
    else hợp lệ
        R->>Tk: luồng duyệt Quản lý → Trưởng phòng → HR
        R-->>L: 201
    end
```

## 6.2 Đổi LWD (UC-OFB-15)

```mermaid
sequenceDiagram
    actor HR
    participant API as HTTP API
    participant P as Offboarding Planning
    participant Clk as Due & Time Status
    participant Rec as Recovery
    participant DB as Database
    HR->>API: POST /offboarding/cases/{id}/lwd
    API->>P: changeLwd
    P->>Clk: tính lại dueAt mọi việc chưa xong, hạn thanh toán
    P->>Rec: dời giờ khoá tài khoản về cuối ngày LWD mới
    P->>DB: lưu tất cả (1 transaction) + outbox thông báo
    P-->>HR: 200, danh sách người phụ trách bận ở lịch mới
```

## 6.3 Cảnh báo tài khoản còn mở sau LWD (BR-OFB-06)

```mermaid
sequenceDiagram
    participant W as Worker
    participant Rec as Recovery
    participant DB as Database
    participant M as Email / Teams
    loop mỗi 5 phút
        W->>Rec: tài khoản chưa khoá có LWD < hôm nay
        Rec->>DB: truy vấn
        Rec-->>W: danh sách
        W->>M: cảnh báo HR + trưởng bộ phận IT (một lần mỗi mức)
    end
```

## 6.4 Tiến độ chung qua Privacy Filter (UC-OFB-13)

```mermaid
sequenceDiagram
    actor L as Người nghỉ
    participant API as HTTP API
    participant P as Offboarding Planning
    participant F as Privacy Filter
    L->>API: GET /offboarding/cases/{id}/tracker
    API->>P: đọc giai đoạn, việc, tin nhắn
    P-->>F: dữ liệu đầy đủ
    F->>F: bỏ kênh nội bộ, công nợ, quyết toán người khác, exit interview,<br/>việc quá hạn của bên khác → "Đang chậm"
    F-->>L: 200
```

## 6.5 Common Errors

| Situation | Expected result |
|---|---|
| Unauthenticated | `401` |
| Forbidden | `403`; không phụ thuộc nút bị ẩn |
| Invalid input | `400` |
| Not found / ngoài phạm vi | `404` |
| Conflict (đã đóng, đã trả, người bận) | `409` |
| Vi phạm quy tắc (báo trước, phát hành, đóng, clearance chưa đủ) | `422` kèm mã BR |
