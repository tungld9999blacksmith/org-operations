# Non-Functional Requirements — HRM · Onboarding V1

> Design status: DRAFT (ngưỡng đề xuất, chờ đội kỹ thuật và HR chốt)
> Implementation status: TARGET; verification is PLANNED unless evidence says otherwise

A requirement is not complete merely because the implementation exists; its verification method must pass under the documented reference workload.

Mã giữ theo catalog cụm HRM ([hrm/requirements/non-functional-requirements.md](../../../requirements/non-functional-requirements.md)); bảng dưới bổ sung cách đo và kiểm chứng cho module Onboarding. `NFR-TIME-01` là mã mới.

| ID | Statement | Rationale | Measurement | Verification method | Status |
|---|---|---|---|---|---|
| NFR-PERF-01 | OCR một giấy tờ shall return in ≤ 15 s; quá thời gian thì xử lý nền và báo khi xong | Người mới nộp trên điện thoại | P95 thời gian OCR theo loại giấy tờ | `PERF-ONB-001` | DRAFT / PLANNED |
| NFR-PERF-02 | Danh sách process, bảng theo dõi shall load in ≤ 2 s (P95) với 500 hồ sơ mở | HR dùng hằng ngày | P95 `listProcesses`, `getReadinessBoard` | `PERF-ONB-002` load test | DRAFT / PLANNED |
| NFR-PERF-03 | Phát hành process 10 người, 12 chặng shall complete in ≤ 5 s | G8 | P95 `publishProcess` | `PERF-ONB-003` | DRAFT / PLANNED |
| NFR-TIME-01 | `timeStatus` shall reflect the server clock within ≤ 1 phút; nhắc và leo thang chạy đúng ngưỡng ± 5 phút | BR-ONB-07, 20 | Độ trễ giữa thời điểm quá hạn và trạng thái/nhắc | `TIME-ONB-001` test với đồng hồ giả | DRAFT / PLANNED |
| NFR-SEC-01 | Ảnh giấy tờ và dữ liệu cá nhân shall be encrypted at rest and in transit | Dữ liệu nhạy cảm | Cấu hình lưu trữ, TLS | `SEC-ONB-001` review | DRAFT / PLANNED |
| NFR-SEC-02 | Phân quyền theo vai trò và phạm vi (Own / Team / Dept / All) shall be enforced in the API | UI không phải ranh giới tin cậy | 0 truy cập trái phép trong bộ test phân quyền | `SEC-ONB-002` API authz tests | DRAFT / PLANNED |
| NFR-SEC-03 | Mỗi lần xem ảnh giấy tờ shall be logged (ai, lúc nào, giấy tờ nào) | Truy vết | 100% lượt xem có log | `SEC-ONB-003` | DRAFT / PLANNED |
| NFR-SEC-04 | Cổng người mới dùng tài khoản tạm, chỉ thấy hồ sơ của mình, hết hạn khi có tài khoản chính thức hoặc hồ sơ huỷ | Người ngoài công ty | Test truy cập chéo hồ sơ | `SEC-ONB-004` | DRAFT / PLANNED |
| NFR-SEC-05 | Link trong thư shall not contain personal data; phải đăng nhập mới xem | Thư có thể bị chuyển tiếp | Rà mẫu thư | `SEC-ONB-005` | DRAFT / PLANNED |
| NFR-PDP-01 | Lưu bản ghi đồng ý (nội dung, phiên bản, thời điểm); cho rút lại | Luật 91/2025/QH15 | Bản ghi đồng ý trước mọi tệp | `PDP-ONB-001` | DRAFT / PLANNED |
| NFR-PDP-02 | Dữ liệu có thời hạn lưu; hết hạn xoá hoặc ẩn danh (ứng viên không nhận việc) | BR-DOC-12 | Job xoá theo chính sách | `PDP-ONB-002` | OPEN (Q-07) |
| NFR-AI-01 | Mọi kết quả AI shall be logged: model, phiên bản, thời điểm, người dùng, đầu vào đã che, đầu ra | AI-4 | 100% gọi AI có log | `AI-ONB-001` | DRAFT / PLANNED |
| NFR-AI-02 | Dữ liệu nhạy cảm shall be masked before AI; không che được thì không gửi | AI-5 | Test bộ mẫu có CCCD, sức khoẻ | `AI-ONB-002` | DRAFT / PLANNED |
| NFR-AI-03 | OCR trả độ tin cậy từng trường; ngưỡng cấu hình theo nhóm trường | BR-DOC-02 | Ngưỡng đổi không cần deploy | `AI-ONB-003` | DRAFT / PLANNED |
| NFR-AI-05 | Khi AI/OCR lỗi hoặc chậm, người dùng vẫn làm được bằng nhập tay | Không phụ thuộc AI | Test ngắt dịch vụ AI | `AI-ONB-005` | DRAFT / PLANNED |
| NFR-AI-06 | AI chạy với quyền của người đang dùng; không có quyền riêng | Least privilege | Test gọi AI bằng vai trò thấp | `AI-ONB-006` | DRAFT / PLANNED |
| NFR-AVAIL-01 | Sẵn sàng ≥ 99,5% trong giờ làm việc | HR, người mới phụ thuộc | Uptime theo tháng | Giám sát | DRAFT / PLANNED |
| NFR-AVAIL-02 | Nhắc hạn, leo thang shall not be lost on restart | BR-ONB-07 | 0 nhắc bị mất trong test khởi động lại | `AVAIL-ONB-002` | DRAFT / PLANNED |
| NFR-AUD-01 | Audit log không sửa, không xoá; lưu theo thời hạn HR/Pháp chế | BR-COM-03, M4 Thanh tra | Quyền DB chỉ INSERT | `AUD-ONB-001` | DRAFT / PLANNED |
| NFR-AUD-02 | Từ một hồ sơ truy được chặng, ticket, giấy tờ, Sổ cấp phát, thư, kết quả AI | Truy vết | Test truy vết đầu-cuối | `AUD-ONB-002` | DRAFT / PLANNED |
| NFR-UX-01 | Tuân thủ design system HRM (prefix `hrm-`) | Nhất quán | Review UI | Design review | DRAFT / PLANNED |
| NFR-UX-02 | Cổng người mới dùng tốt trên điện thoại (chụp, tải giấy tờ) | Người mới dùng điện thoại | Test 360 px | `A11Y-ONB-002` | DRAFT / PLANNED |
| NFR-UX-03 | Tiếng Việt; ngày `dd/mm/yyyy`, giờ 24h | Người dùng VN | Review | Design review | DRAFT / PLANNED |
| NFR-ACC-001 | Trạng thái không chỉ thể hiện bằng màu; điều khiển dùng được bằng bàn phím, focus rõ | WCAG 2.1 AA | Kiểm tra axe + bàn phím | `A11Y-ONB-001` | DRAFT / PLANNED |
| NFR-INT-01 | V1 nhận dữ liệu offer bằng file; có điểm nối API cho giai đoạn sau | eHiring chưa chốt (Q-02) | Import file thành công | `INT-ONB-001` | DRAFT / PLANNED |
| NFR-INT-02 | Email và thông báo dùng chung dịch vụ với nền tảng ticket | Một kênh thông báo | Review kiến trúc | ADR-005 | DRAFT / PLANNED |

## Reference workload

- 500 hồ sơ onboarding đang mở; 50 process đang chạy; trung bình 12 chặng, 3 kết quả / chặng.
- 50 người dùng đồng thời (HR, back-office); đợt cao điểm 200 người mới / tháng; 10 giấy tờ / người.
- Tệp giấy tờ tối đa 10 MB; PDF, JPG, PNG.

## Open operational policies

Thời hạn lưu dữ liệu ứng viên không nhận việc (Q-07), nơi xử lý OCR/AI trong hay ngoài nước (Q-15, NFR-PDP-05), sao lưu và RPO/RTO phụ thuộc nền tảng triển khai chưa chốt.
