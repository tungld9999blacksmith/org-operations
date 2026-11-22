# 11. Risks and Technical Debt

## 11.1 Architecture Risk

| ID | Risk | Consequence | Direction |
| -- | ---- | ----------- | --------- |
| R-01 | Bảy quyết định D-OFB-01…07 chưa chốt | Làm lại bàn giao, quyết toán, cổng nghỉ việc | Chốt trước khi viết code các story liên quan; giữ ngoài backlog |
| R-02 | Payroll API (D-OFB-05) trái NFR-INT-01 | Đổi phạm vi V1 | ADR-011: interface xuất, V1 dùng file |
| R-03 | Sổ cấp phát trống cho nhân viên vào trước khi có hệ thống | Thu hồi sót | Kê khai bổ sung, ghi người thêm (BR-OFB-05) |
| R-04 | Người nghỉ không truy cập được sau LWD | Không nhận giấy tờ, quyết toán | Tài khoản tạm qua email cá nhân (NFR-SEC-06) |
| R-05 | Rò dữ liệu riêng tư qua tin nhắn, thông báo | Vi phạm BR-OFB-16 | Privacy Filter (ADR-010), test theo vai trò |
| R-06 | Phụ thuộc engine và M3 dùng chung với Onboarding | Thay đổi lan sang module khác | Test hồi quy chung (ADR-009) |

| R-08 | Một người làm cả hai module | Offboarding trễ nếu Onboarding kéo dài | Dùng lại engine, màn soạn, màn theo dõi (ADR-009); chỉ code phần riêng (LWD, bàn giao, thu hồi, clearance) |

## 11.2 Technical Debt

| ID | Debt | Notes |
| -- | ---- | ----- |
| TD-01 | Prototype dùng đồng hồ giả khác nhau giữa các màn; dữ liệu không liên thông | Chỉ demo |
| TD-02 | Màn nhận bàn giao có link và gợi ý từ Jira/Teams/Outlook | Có thể trái D-OFB-04 |
| TD-03 | Chưa có màn đơn nghỉ việc, exit interview, quyết toán, hộp ticket offboarding | Target only |

## 11.3 Decision Status

| Topic | Status |
| ----- | ------ |
| Engine, Sổ cấp phát dùng chung | Accepted |
| Privacy Filter | Accepted |
| Payroll file / API | Proposed — OPEN |
| Lưu nội dung bàn giao | OPEN |
| Ngưỡng Sắp đến hạn; quá hạn có chặn đóng không | OPEN |
