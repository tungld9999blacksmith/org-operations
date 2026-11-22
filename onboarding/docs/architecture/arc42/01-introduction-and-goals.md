# 1. Introduction and Goals

Tóm tắt; chi tiết ở [01-scope.md](../../01-scope.md).

## 1.1 Requirements Overview

### Problem

HR điều phối 4–6 bộ phận cho mỗi người mới qua email, chat, Excel; không có kế hoạch chung theo giờ, theo chặng, nên việc trễ chỉ lộ ra vào ngày đầu. Back-office nhận yêu cầu rời rạc, không có cách nhận/từ chối chính thức; người mới không biết nộp gì, đến đâu, gặp ai.

### Business goal (V1)

- G1 Người mới sẵn sàng ngay ngày đầu (≥ 95% có máy, tài khoản, thẻ trước 09:00 D0).
- G4 Không việc nào bị quên (≥ 90% xong đúng hạn) và G7 biết sớm ai không nhận việc.
- G2, G3 Hồ sơ đủ, đúng, giảm nhập tay; G8 lập một đợt 5 người ≤ 30 phút.

### Functional scope (mapped to feature catalog)

| ID | Capability |
| -- | ---------- |
| F-ONB-16, 17, 19, 03, 01 | Lập kế hoạch: process, timeline chặng, khác nhau theo người, checklist chuẩn bị, mẫu |
| F-ONB-18, 20, 21, 04, 28 | Điều phối: chỉ định, kết quả cần đạt, ticket tuỳ chỉnh, ticket back-office, hộp ticket |
| F-ONB-27, 13, 14 | Thời gian: trạng thái thời gian, bảng theo dõi, đổi D0 |
| F-ONB-05, 06, 07, 08, 12 | Hồ sơ, giấy tờ, thư, ký |
| F-ONB-24, 09, 10, 11 | Theo dõi chung, hội nhập |
| F-ONB-26, 23 | AI hỗ trợ (soạn nháp; trợ lý chờ Q-27) |
| F-ONB-22, 15 | Truy vết tài liệu, đóng hồ sơ |

### Non-goals (V1)

Tuyển dụng, cấp quyền IT tự động, kho tài sản, lịch Outlook/Teams, chữ ký số, nội dung khoá học, đánh giá thử việc, AI tự gửi/duyệt/tính số.

## 1.2 Quality Goals

| ID | Quality Goal | Why it matters |
| -- | ------------ | -------------- |
| QG-1 | Đúng hạn, đúng trạng thái (time correctness) | Mục tiêu G1, G4 phụ thuộc vào hạn và "Quá hạn" chính xác; sai giờ làm mất niềm tin |
| QG-2 | Bảo mật, phân quyền theo phạm vi | Giấy tờ cá nhân, dữ liệu định danh; nhiều bên ngoài HR cùng dùng |
| QG-3 | Truy vết (auditability) | Ai làm gì, lúc nào, tài liệu do người hay AI soạn; phục vụ Thanh tra M4 |
| QG-4 | AI an toàn, có kiểm soát | AI chỉ gợi ý; che dữ liệu; hệ thống chạy được khi AI lỗi |
| QG-5 | Dễ dùng cho từng vai trò | Mỗi bên thấy đúng việc của mình; người mới dùng trên điện thoại |

## 1.3 Stakeholders

| Stakeholder | Concerns |
| ----------- | -------- |
| HR Onboarding (`ONB_HR`) | Lập nhanh, biết sớm việc trễ, ai từ chối |
| HR Admin (`ONB_HR_ADMIN`) | OCR đúng, không bỏ sót trường định danh |
| Người mới (`NEW_HIRE`) | Biết việc tiếp theo, nộp hồ sơ dễ, dữ liệu được bảo vệ |
| Quản lý, Buddy | Biết người mới đã nhận gì; kế hoạch hội nhập |
| Support staff / lead | Yêu cầu rõ, có hạn, nhận/từ chối chính thức |
| Pháp chế, DPO | Đồng ý xử lý dữ liệu, thời hạn lưu, nơi xử lý AI |
| Thanh tra (M4) | Audit log không sửa được |
| Developers / maintainers | Ranh giới module rõ, stack được chốt sớm |
