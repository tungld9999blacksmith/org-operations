# 11. Risks and Technical Debt

## 11.1 Architecture Risk

| ID | Risk | Consequence | Direction |
| -- | ---- | ----------- | --------- |
| R-01 | ~~Stack frontend, DBMS chưa chốt~~ | — | Đã chốt 22/11/2026: React, PostgreSQL (ADR-001, 004) |
| R-02 | Phụ thuộc nền tảng ticket M3 chưa có loại ticket thực hiện | Onboarding không giao việc được | Ưu tiên loại ticket thực hiện trong M3 P1 |
| R-03 | Lịch rảnh không có nguồn tin cậy (Q-28) | Chỉ định sai người | V1 lịch nhập trong HRM; người nhận vẫn được từ chối |
| R-04 | Chat trợ lý trái BR-COM-04 (Q-27) | Phải bỏ F-ONB-23, 25 | Mọi tính năng trợ lý có đường thay bằng nút, form |
| R-05 | Nơi xử lý OCR/AI chưa chốt (Q-15) | Không triển khai được OCR | AI Gateway cho phép đổi nhà cung cấp; nhập tay luôn dùng được |
| R-06 | Ngưỡng "Sắp đến hạn", ngày làm việc hay giờ làm việc chưa chốt | Báo sai, mất tin | Ngưỡng cấu hình; mặc định đề xuất ghi rõ |
| R-07 | Cổng người mới mở ra Internet | Bề mặt tấn công | Tài khoản tạm, giới hạn tốc độ, chỉ dữ liệu của mình |
| R-08 | Một người phát triển (bus factor 1) | Chậm tiến độ, mất tri thức khi vắng | Tài liệu là nguồn sự thật; ADR ghi lý do; test tự động; mỗi sprint xong lát dọc chạy được |
| R-09 | Phạm vi lớn (61 + 53 operation) so với năng lực một người | Trễ V1 | Làm P1 Must trước; P2/P3 sau; cắt theo [09-step-7-readiness](../../09-step-7-readiness.md) |
| R-10 | IdP chưa chốt (ADR-016) | Không đăng nhập được môi trường thật | Dev dùng IdP giả lập; tách cấu hình OIDC |
| R-11 | API, job nền, SPA chung một tiến trình (ADR-015) | Job nặng (OCR) làm chậm API | Hàng đợi có giới hạn song song; tách `hrm-worker` khi cần |

## 11.2 Technical Debt

| ID | Debt | Notes |
| -- | ---- | ----- |
| TD-01 | Prototype dùng đồng hồ giả, dữ liệu mẫu khác nhau giữa các màn | Chỉ phục vụ demo |
| TD-02 | ~~Màn P-ONB-01, 04, 07, 08 còn bố cục v1~~ | Đã xử lý ở prototype ver-2 và bản React |
| TD-03 | Tài liệu cũ (PRD, user-stories, IA) và bộ docs theo template song song | Hợp nhất khi chốt V1 |
| TD-04 | `hrm-web` dùng store mock (`src/lib/store.ts`) | Thay bằng TanStack Query theo `operationId` ở từng sprint |
| TD-05 | `HRM.Api/Program.cs` còn endpoint mẫu `/weatherforecast` | Xoá ở Sprint 1 |
| TD-06 | ~~`HRM.Web` (Blazor) vẫn trong AppHost~~ — đã gỡ 22/11/2026 (ADR-018), mã cũ ở `_to_delete/src-legacy-2026-11-22` | Đóng |

## 11.3 Decision Status

| Topic | Status |
| ----- | ------ |
| Backend ASP.NET Core modular monolith | Accepted (ADR-002) |
| Frontend React | Accepted (ADR-001) |
| PostgreSQL | Accepted (ADR-004) |
| EF Core, MediatR, một container, kiểm thử | Accepted (ADR-013, 014, 015, 017) |
| IdP; vùng AWS S3 production | OPEN (ADR-016); ADR-008 đã chấp nhận, vùng chờ Q-15 |
| Ticket qua M3 | Accepted |
| Time status ở backend | Accepted; ngưỡng OPEN |
| Chat trợ lý | OPEN (Q-27) |
