# Non-Functional Requirements — HRM · Offboarding V1

> Design status: DRAFT (ngưỡng đề xuất, chờ đội kỹ thuật và HR chốt)
> Implementation status: TARGET; verification is PLANNED unless evidence says otherwise

A requirement is not complete merely because the implementation exists; its verification method must pass under the documented reference workload.

Mã giữ theo catalog cụm HRM ([hrm/requirements/non-functional-requirements.md](../../../requirements/non-functional-requirements.md)) và [Onboarding NFR](../../../onboarding/docs/requirements/non-functional-requirements.md). Bảng dưới ghi các yêu cầu có trọng tâm riêng ở Offboarding; yêu cầu dùng chung (SEC-01…03, AI-01…06, AUD, UX, ACC) áp dụng nguyên.

| ID | Statement | Rationale | Measurement | Verification method | Status |
|---|---|---|---|---|---|
| NFR-PERF-02 | Danh sách hồ sơ offboarding, tiến độ chung shall load in ≤ 2 s (P95) với 200 hồ sơ mở | HR dùng hằng ngày | P95 `listOffboardings`, `getOffboardingTracker` | `PERF-OFB-001` | DRAFT / PLANNED |
| NFR-TIME-01 | `timeStatus` khớp đồng hồ máy chủ trong ≤ 1 phút; nhắc, leo thang đúng ngưỡng ± 5 phút | BR-OFB-17 | Độ trễ trạng thái, nhắc | `TIME-OFB-001` đồng hồ giả | DRAFT / PLANNED |
| NFR-OFB-01 | Cảnh báo "tài khoản còn mở sau LWD" shall fire within ≤ 5 phút sau 23:59 LWD | BR-OFB-06, GO1 | Thời điểm cảnh báo | `TIME-OFB-002` | DRAFT / PLANNED |
| NFR-OFB-02 | Đổi LWD shall recompute mọi `dueAt`, giờ khoá, hạn thanh toán trong một transaction ≤ 3 s | Không lệch lịch thu hồi | P95 `changeLastWorkingDay` | `PERF-OFB-002` | DRAFT / PLANNED |
| NFR-SEC-02 | Công nợ, quyết toán, exit interview shall not be returned to roles without permission, kể cả trong tin nhắn, thông báo | BR-OFB-16, quyền riêng tư | 0 rò rỉ trong bộ test theo vai trò | `SEC-OFB-001` | DRAFT / PLANNED |
| NFR-SEC-06 | Người nghỉ mất quyền truy cập hệ thống công ty cuối ngày LWD nhưng vẫn xem được cổng nghỉ việc (giấy tờ, quyết toán) qua tài khoản tạm tới khi đóng hồ sơ | Vẫn cần nhận giấy tờ sau LWD | Test truy cập sau LWD | `SEC-OFB-002` | OPEN |
| NFR-SEC-07 | Nội dung bàn giao dự án không lưu trong HRM nếu D-OFB-04 được chốt | Bí mật dự án | Rà schema, payload | `SEC-OFB-003` | OPEN (D-OFB-04) |
| NFR-PDP-02 | Dữ liệu nhân viên đã nghỉ có thời hạn lưu; hết hạn ẩn danh | Luật 91/2025/QH15 | Job theo chính sách | `PDP-OFB-001` | OPEN (Q-07) |
| NFR-INT-01 | V1 xuất đầu vào quyết toán bằng file; có điểm nối API cho giai đoạn sau | Payroll chưa chốt | Xuất file đúng định dạng | `INT-OFB-001` | DRAFT — mâu thuẫn D-OFB-05 |
| NFR-AVAIL-02 | Lịch khoá tài khoản, nhắc, leo thang không bị mất khi khởi động lại | BR-OFB-06 | 0 lịch bị mất | `AVAIL-OFB-001` | DRAFT / PLANNED |
| NFR-AUD-02 | Từ một hồ sơ truy được đơn, bàn giao, thu hồi, clearance, quyết toán, giấy tờ, kết quả AI | Thanh tra M4 | Test truy vết | `AUD-OFB-001` | DRAFT / PLANNED |

## Reference workload

- 200 hồ sơ offboarding đang mở; trung bình 13 chặng, 6 hạng mục thu hồi, 8 hạng mục bàn giao / người.
- Đợt cắt giảm tối đa 100 người cùng LWD.
- 50 người dùng đồng thời.

## Open operational policies

Thời hạn lưu dữ liệu nhân viên đã nghỉ (Q-07); tích hợp Payroll (D-OFB-05); cách người nghỉ truy cập sau LWD (NFR-SEC-06).
