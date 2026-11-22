# 4. Solution Strategy

## 4.1 Strategy in One Sentence

Offboarding dùng lại engine process, Due & Time Status, Ticket M3 và Sổ cấp phát của HRM; mọi thứ gắn với LWD (hạn, giờ khoá, hạn thanh toán) được tính ở backend, và mọi phản hồi đi qua một bộ lọc quyền riêng tư trước khi tới người dùng.

## 4.2 Goal-to-Solution Mapping

| Goal | Strategy |
|---|---|
| QG-1 Đúng hạn theo LWD | `dueAt` tính từ LWD; đổi LWD tính lại trong một transaction; Worker cảnh báo tài khoản mở sau LWD và hạn thanh toán |
| QG-2 Quyền riêng tư | Privacy Filter duy nhất cho phản hồi, tin nhắn, thông báo; exit interview chỉ tổng hợp |
| QG-3 Truy vết | Audit chỉ thêm; mỗi xác nhận bàn giao, thu hồi, clearance ghi người, thời điểm |
| QG-4 Không mặc định an toàn giả | Clearance có trạng thái `NO_RESPONSE` riêng; khoá tài khoản chỉ xong khi IT xác nhận |
| QG-5 Dễ dùng | Cổng nghỉ việc, màn nhận bàn giao riêng; người nghỉ thấy "Đang chậm" thay vì chi tiết nội bộ |
| GO1, GO2 | Danh sách thu hồi nạp từ Sổ cấp phát; ticket khoá có giờ cuối ngày LWD |
| GO3 | Đầu vào quyết toán gom tự động; cảnh báo còn 3 ngày |

## 4.3 Dependency Direction

```mermaid
flowchart LR
    ui["Web Frontend<br/><i>Presentation</i>"]
    api["HTTP API<br/><i>Transport</i>"]
    access["Identity & Access<br/>+ Privacy Filter<br/><i>Security policy</i>"]
    domain["Resignation, Planning, Handover,<br/>Recovery, Settlement<br/><i>Business rules</i>"]
    persistence["Persistence"]
    db[("Database")]
    ui --> api --> access --> domain --> persistence --> db
    style domain fill:#1168bd,color:#fff
```

Frontend không ẩn dữ liệu riêng tư thay backend; component nghiệp vụ không tự lọc theo vai trò ngoài Privacy Filter.

## 4.4 Technology Decisions

Stack: React SPA + ASP.NET Core API + PostgreSQL, một container `hrm-api` (ADR-001, 002, 004, 013–017). Dùng chung ADR-001…008 (xem [Onboarding](../../../../onboarding/docs/architecture/arc42/09-architecture-decisions.md)); quyết định riêng ADR-009…012 ở [mục 9](09-architecture-decisions.md).
