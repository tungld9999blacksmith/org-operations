# INVEST Requirements — HRM · Offboarding V1

> Design status: TARGET V1

Each requirement is small enough to implement and test independently. Cross-cutting authentication, authorization, validation, auditing, time-status calculation, privacy of debts and exit interviews, and error handling are acceptance constraints, not hidden features.

US-OFB-01…13 lấy từ [01-requirements.md](../01-requirements.md#7-user-stories-invest); US-OFB-14…25 bổ sung từ prototype. Mỗi story trỏ tới đúng một `AC-UC-OFB-xx` ở [06-acceptance-criteria.md](06-acceptance-criteria.md).

## INVEST checklist

| Principle | Application in this backlog |
|---|---|
| Independent | Engine hồ sơ (US-OFB-14) dùng chung với Onboarding; các story khác chỉ phụ thuộc engine, Sổ cấp phát hoặc một story ghi rõ |
| Negotiable | Thời hạn báo trước theo luật là cố định; ngưỡng nhắc, Sắp đến hạn, hạn clearance là cấu hình. Quyết định D-OFB-01…07 để ngoài backlog cho tới khi chốt |
| Valuable | Mỗi story gắn GO1–GO5 hoặc một nghĩa vụ pháp lý |
| Estimable | Story point Fibonacci; story 8 SP có cách tách |
| Small | Không story nào > 8 SP |
| Testable | AC quan sát được, kèm mã lỗi API và quy tắc ẩn thông tin |

## Product backlog

Value = MoSCoW · story point.

| ID | User story | Value | Dependencies | Acceptance criteria |
|---|---|---|---|---|
| US-OFB-01 | Là nhân viên, tôi muốn nộp đơn nghỉ việc và biết LWD sớm nhất, để chọn ngày đúng luật. | Must · 5 | None | AC-UC-OFB-01 |
| US-OFB-02 | Là quản lý, tôi muốn thấy bối cảnh (việc, tài sản, phép, cam kết) khi duyệt đơn, để quyết định đúng. | Should · 5 | US-OFB-01 | AC-UC-OFB-01 |
| US-OFB-03 | Là HR, tôi muốn hồ sơ tự lấy danh sách phải thu hồi từ Sổ cấp phát, để không sót. | Must · 5 | US-OFB-14 | AC-UC-OFB-02 |
| US-OFB-04 | Là người nghỉ, tôi muốn một danh sách rõ ràng việc phải làm trước ngày cuối, để không bị thiếu. | Must · 3 | US-OFB-14 | AC-UC-OFB-13 |
| US-OFB-05 | Là người nhận bàn giao, tôi muốn xác nhận, hỏi lại hoặc trả lại từng hạng mục, để chỉ nhận khi đủ. | Must · 5 | US-OFB-18 | AC-UC-OFB-03 |
| US-OFB-06 | Là nhân viên IT, tôi muốn ticket khoá tài khoản có giờ thực hiện theo LWD và đổi theo LWD, để khoá đúng lúc. | Must · 3 | US-OFB-14 | AC-UC-OFB-05 |
| US-OFB-07 | Là HR, tôi muốn được cảnh báo khi sau LWD còn tài khoản mở, để xử lý ngay. | Must · 3 | US-OFB-06 | AC-UC-OFB-05 |
| US-OFB-08 | Là kế toán, tôi muốn xác nhận công nợ hoặc ghi khoản tồn kèm căn cứ, để không thất thoát. | Must · 5 | US-OFB-14 | AC-UC-OFB-06 |
| US-OFB-09 | Là C&B, tôi muốn bảng đầu vào quyết toán gom sẵn, mỗi số có nguồn, để chuyển Payroll đúng hạn. | Must · 8 | US-OFB-08 | AC-UC-OFB-07 |
| US-OFB-10 | Là HR, tôi muốn theo dõi hạn thanh toán LWD + 14 ngày làm việc, để không trễ hạn luật định. | Must · 3 | US-OFB-14 | AC-UC-OFB-14 |
| US-OFB-11 | Là HR, tôi muốn giấy tờ nghỉ việc soạn sẵn, theo dõi ký và trả giấy tờ gốc, để phát hành nhanh. | Should · 5 | US-OFB-14 | AC-UC-OFB-07 |
| US-OFB-12 | Là HR, tôi muốn ghi exit interview và xem xu hướng ẩn danh, để cải thiện giữ người. | Could · 5 | None | AC-UC-OFB-08 |
| US-OFB-13 | Là nhân viên, tôi muốn rút đơn khi đổi ý và công ty đồng ý, để tiếp tục làm việc. | Should · 3 | US-OFB-01 | AC-UC-OFB-01 |
| US-OFB-14 | Là HR, tôi muốn tạo hồ sơ cho một người hoặc một đợt cùng LWD, chặng sinh theo lý do nghỉ, để không lập tay. | Must · 5 | None | AC-UC-OFB-10 |
| US-OFB-15 | Là HR, tôi muốn chỉ định phụ trách và tạo ticket theo mẫu (thu hồi, khoá, clearance) hoặc AI tổng hợp, để giao việc rõ. | Must · 8 | US-OFB-14 | AC-UC-OFB-11 |
| US-OFB-16 | Là bên được giao, tôi muốn đánh done từng kết quả cần đạt, để HR thấy tiến độ thật. | Must · 5 | US-OFB-14 | AC-UC-OFB-12 |
| US-OFB-17 | Là người nghỉ, tôi muốn hỏi trợ lý về thủ tục, để không phải hỏi HR từng việc. | Could · 5 | US-OFB-04, Q-27 | AC-UC-OFB-13 |
| US-OFB-18 | Là người nghỉ, tôi muốn lập danh mục bàn giao và gửi người nhận, để bàn giao có xác nhận. | Must · 5 | US-OFB-14 | AC-UC-OFB-03 |
| US-OFB-19 | Là người nhận, tôi muốn đặt buổi chuyển giao có kiểm tra lịch và báo nhận đủ cho quản lý, để tiếp nhận có kế hoạch. | Should · 5 | US-OFB-05 | AC-UC-OFB-03 |
| US-OFB-20 | Là các bên, chúng tôi muốn cập nhật tiến độ và trao đổi trên màn chung, để không nhắn rời rạc. | Should · 5 | US-OFB-14 | AC-UC-OFB-13 |
| US-OFB-21 | Là HR và bên phụ trách, tôi muốn mỗi chặng, việc, ticket hiện trạng thái thời gian, để biết việc nào trễ trước LWD. | Must · 5 | US-OFB-14, 16 | AC-UC-OFB-14 |
| US-OFB-22 | Là HR, tôi muốn đổi LWD và mọi hạn, giờ khoá, hạn thanh toán tính lại, để không sửa tay. | Must · 3 | US-OFB-14 | AC-UC-OFB-15 |
| US-OFB-23 | Là HR, tôi muốn đóng hồ sơ khi đủ điều kiện, hoặc đóng có tồn đọng kèm người theo dõi, để kết thúc đúng. | Must · 3 | US-OFB-09 | AC-UC-OFB-09 |
| US-OFB-24 | Là HR, tôi muốn xem tài liệu đã export và ai tạo, để truy vết. | Should · 3 | US-OFB-15 | AC-UC-OFB-11 |
| US-OFB-25 | Là IT / Hành chính, tôi muốn ghi tình trạng khi nhận lại tài sản và cập nhật Sổ cấp phát, để thu hồi đủ. | Must · 3 | US-OFB-03 | AC-UC-OFB-04 |

Tổng V1: Must 17 story / 77 SP · Should 6 / 26 · Could 2 / 10.

### Stories chờ quyết định (ngoài backlog)

| ID | User story | Quyết định |
|---|---|---|
| US-OFB-26 | Là quản lý, tôi muốn tạo đề xuất nghỉ cho nhân viên (không đạt thử việc, bỏ việc). | D-OFB-01 |
| US-OFB-27 | Là HR, tôi muốn xuất giấy tờ để ký bản cứng và tải bản đã ký làm bằng chứng. | D-OFB-03 |
| US-OFB-28 | Là người nhận, tôi muốn chỉ xác nhận mã hạng mục, nội dung ở hệ thống dự án. | D-OFB-04 |
| US-OFB-29 | Là C&B, tôi muốn số ngày phép thanh toán theo form chính sách và gửi Payroll qua API. | D-OFB-05 |
| US-OFB-30 | Là người nghỉ và bên nhận tài sản, chúng tôi muốn cùng xác nhận có bằng chứng khi trả tài sản. | D-OFB-06 |
| US-OFB-31 | Là người nghỉ, tôi muốn trợ lý chỉ việc tiếp theo: giờ, nơi, gặp ai, làm gì. | D-OFB-07, Q-27 |

## Per-story INVEST review

`PASS` means the current design provides enough information for planning and acceptance. It does not claim that implementation or tests already exist.

| Story | I | N | V | E | S | T | Notes |
|---|---|---|---|---|---|---|---|
| US-OFB-01 | PASS | PASS | PASS | PASS | PASS | PASS | Thời hạn báo trước BR-OFB-01; ngành đặc thù ngoài V1 |
| US-OFB-02 | PASS | PASS | PASS | PASS | PASS | PASS | Tóm tắt AI có nhãn |
| US-OFB-03 | PASS | PASS | PASS | PASS | PASS | PASS | Sổ cấp phát từ Onboarding; dữ liệu cũ kê khai bổ sung |
| US-OFB-04 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-OFB-05 | PASS | OPEN | PASS | PASS | PASS | PASS | Nội dung hạng mục phụ thuộc D-OFB-04 |
| US-OFB-06 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-OFB-07 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-OFB-08 | PASS | PASS | PASS | PASS | PASS | PASS | Không mặc định "không tồn" |
| US-OFB-09 | PASS | OPEN | PASS | OPEN | OPEN | PASS | Tách: gom công/phép · khấu trừ · xuất file. Payroll API chờ D-OFB-05 |
| US-OFB-10 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-OFB-11 | PASS | OPEN | PASS | PASS | PASS | PASS | Bản cứng chờ D-OFB-03 |
| US-OFB-12 | PASS | PASS | PASS | PASS | PASS | PASS | Ngưỡng nhóm 5 người là cấu hình |
| US-OFB-13 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-OFB-14 | PASS | PASS | PASS | PASS | PASS | PASS | Đã có prototype |
| US-OFB-15 | PASS | PASS | PASS | PASS | OPEN | PASS | Tách: mẫu ticket · AI tổng hợp · kèm email |
| US-OFB-16 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-OFB-17 | PASS | OPEN | OPEN | PASS | PASS | PASS | Trái BR-COM-04 nếu giữ quyết định 15/11 |
| US-OFB-18 | PASS | OPEN | PASS | PASS | PASS | PASS | D-OFB-04 |
| US-OFB-19 | PASS | PASS | PASS | OPEN | PASS | PASS | Nguồn lịch rảnh (Q-28) |
| US-OFB-20 | PASS | OPEN | PASS | PASS | PASS | PASS | Quyền ghi kênh chung của back-office chưa chốt |
| US-OFB-21 | PASS | OPEN | PASS | PASS | PASS | PASS | Ngưỡng Sắp đến hạn, quá hạn có chặn đóng không (D-OFB-08) |
| US-OFB-22 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-OFB-23 | PASS | PASS | PASS | PASS | PASS | PASS | BR-OFB-15 |
| US-OFB-24 | PASS | PASS | PASS | PASS | PASS | PASS | |
| US-OFB-25 | PASS | OPEN | PASS | PASS | PASS | PASS | Bằng chứng hai bên D-OFB-06 |

## Cross-cutting acceptance constraints

- Tập vai trò cố định: `OFB_HR`, `LEAVER`, `LINE_MANAGER`, `APPROVER`, `HANDOVER_RECEIVER`, `CB_STAFF`, `SUPPORT_STAFF`, `SUPPORT_LEAD`.
- Phân quyền theo vai trò và phạm vi do backend cưỡng chế; công nợ, quyết toán, exit interview không trả cho vai trò không có quyền.
- LWD sớm nhất, hạn, trạng thái thời gian, số ngày phép, số quyết toán do backend tính (AI-2).
- Không ai duyệt đơn của chính mình (BR-OFB-03).
- Lỗi theo Problem Details với `errorCode` chuẩn; vi phạm quy tắc trả `422` kèm mã BR.
- Tệp bằng chứng, giấy tờ mã hoá khi lưu; mỗi lượt xem ghi log.

**Related:** [Use cases](03-use-cases.md) · [Acceptance criteria](06-acceptance-criteria.md) · [API contract](api/openapi.yaml)
