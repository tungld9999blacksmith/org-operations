# 1. Introduction and Goals

Tóm tắt; chi tiết ở [01-scope.md](../../01-scope.md).

## 1.1 Requirements Overview

### Problem

Offboarding đang chạy bằng Excel và email: LWD tính tay, tài khoản còn mở sau ngày cuối, clearance im lặng bị hiểu là "không tồn", bàn giao không có xác nhận, hạn thanh toán 14 ngày làm việc dễ trễ.

### Business goal (V1)

- GO1 Không còn quyền truy cập sau LWD; GO2 thu hồi đủ theo Sổ cấp phát.
- GO3 Đầu vào quyết toán gửi trong hạn luật định; GO4 bàn giao có xác nhận của quản lý.
- GO5 Việc, kết quả cần đạt xong đúng hạn; quá hạn hiện ngay ở từng bước.

### Functional scope (mapped to feature catalog)

| ID | Capability |
| -- | ---------- |
| F-OFB-01 | Đơn nghỉ việc, LWD sớm nhất, duyệt, rút đơn |
| F-OFB-02, 13, 14, 15 | Hồ sơ theo LWD, chặng, chỉ định, ticket, kết quả, checklist |
| F-OFB-03, 17 | Bàn giao, màn nhận bàn giao |
| F-OFB-04, 05 | Thu hồi tài sản, khoá tài khoản |
| F-OFB-06, 07, 08 | Clearance, đầu vào quyết toán, giấy tờ |
| F-OFB-09, 10, 11 | Exit interview, thông báo, bảng theo dõi |
| F-OFB-16, 18, 19, 20 | Cổng nghỉ việc, tiến độ chung, trạng thái thời gian, tài liệu |
| F-OFB-12 | AI hỗ trợ (không tính số, không xác nhận) |

### Non-goals (V1)

Tính lương, nộp BHXH, kỷ luật sa thải, khoá tài khoản tự động, chữ ký số; F-OFB-21…23 chờ quyết định.

## 1.2 Quality Goals

| ID | Quality Goal | Why it matters |
| -- | ------------ | -------------- |
| QG-1 | Đúng hạn theo LWD và luật | LWD, giờ khoá, hạn thanh toán sai gây rủi ro pháp lý và an ninh |
| QG-2 | Bảo mật, quyền riêng tư | Công nợ, quyết toán, exit interview, nội dung dự án không lộ cho người không có quyền |
| QG-3 | Truy vết | Ai xác nhận bàn giao, thu tài sản, clearance, lúc nào |
| QG-4 | Không mặc định an toàn giả | Clearance, khoá tài khoản không được tự coi là xong |
| QG-5 | Dễ dùng cho người nghỉ, người nhận | Người nghỉ biết việc của mình, người nhận biết phải nhận gì |

## 1.3 Stakeholders

| Stakeholder | Concerns |
| ----------- | -------- |
| HR / HRBP (`OFB_HR`) | LWD đúng, không trễ hạn, đóng hồ sơ sạch |
| Người nghỉ (`LEAVER`) | Biết việc phải làm, nhận đủ quyết toán, giấy tờ |
| Quản lý (`LINE_MANAGER`), Approver | Bàn giao đủ, không mất người nắm việc |
| Người nhận (`HANDOVER_RECEIVER`) | Nhận đủ, có quyền hệ thống đúng lúc |
| C&B, Kế toán | Số có căn cứ, không thất thoát |
| IT, An ninh | Khoá đúng giờ, không sót quyền |
| Pháp chế | Thời hạn báo trước, thanh toán, giấy tờ gốc |
