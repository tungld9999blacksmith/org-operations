# PRD — Cụm nghiệp vụ quản lý của HR (Onboarding, Offboarding, Ticket, Thanh tra)

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.1 · 17/11/2026
>
> Owner: @Tùng · Author: BA/HR (AI assisted with the draft)

[← Back to README](README.md)

## 1. Problem

| Ai | Đang gặp gì |
|---|---|
| **HR** | Onboarding chạy bằng email, chat và file Excel. Mỗi nhân viên mới HR phải nhắc 4–6 bộ phận. Không biết việc nào đang trễ cho tới ngày đầu tiên |
| **Back-office** (IT, Hành chính, An ninh, C&B) | Nhận yêu cầu rời rạc, thiếu thông tin (ngày vào, vị trí, cấu hình máy), không có hạn rõ ràng |
| **Quản lý trực tiếp** | Không có khung hội nhập: giới thiệu, policy phòng ban, tài liệu, lộ trình những ngày đầu phụ thuộc từng người |
| **Nhân viên mới** | Không biết phải nộp gì, ký gì, đến đâu, gặp ai, gửi xe ở đâu. Ngày đầu chưa có máy, chưa có tài khoản |
| **HR (hồ sơ)** | Nhập tay thông tin từ giấy tờ, đối chiếu bản cứng – bản mềm bằng mắt, dễ sót và sai |
| **Công ty (lúc nhân viên nghỉ)** | Tài sản không thu hồi đủ, tài khoản còn mở sau ngày nghỉ, công việc bàn giao thiếu, quyết toán và chốt sổ chậm |

## 2. Mục tiêu và chỉ số

Chỉ số dưới đây là **đề xuất**, cần chốt baseline và ngưỡng với HR (Q-01).

| # | Mục tiêu | Chỉ số đo | Ngưỡng đề xuất |
|---|---|---|---|
| G1 | Nhân viên mới sẵn sàng làm việc ngay ngày đầu | % nhân viên có đủ máy, tài khoản, thẻ trước 09:00 ngày D0 | ≥ 95% |
| G2 | Hồ sơ đầy đủ và đúng | % hồ sơ đủ giấy tờ bắt buộc tại D+7 | ≥ 90% |
| G3 | Giảm nhập tay | % trường hồ sơ được điền từ OCR mà HR không phải sửa | ≥ 80% |
| G4 | Không đầu việc nào bị quên | % đầu việc onboarding/offboarding hoàn thành đúng hạn | ≥ 90% |
| G5 | Nghỉ việc sạch | % hồ sơ offboarding thu hồi 100% tài sản và quyền truy cập tại ngày làm việc cuối | 100% quyền; ≥ 98% tài sản |
| G6 | Quyết toán đúng hạn | % hồ sơ thanh toán xong trong hạn luật định (14 ngày làm việc) | 100% |

## 3. Người dùng

| Role | Main work in the group |
|---|---|
| **HR Onboarding / HRBP** | Khởi tạo và điều phối hồ sơ, gửi thông tin, tổ chức định hướng, kiểm tra giấy tờ |
| **HR Admin (hồ sơ)** | Đối chiếu kết quả OCR, xác nhận bản cứng |
| **C&B** | Hợp đồng, BHXH, thuế, quyết toán |
| **Back-office**: IT, Hành chính, An ninh/Lễ tân, Kế toán | Nhận và hoàn thành ticket cấp phát, thu hồi, xác nhận công nợ |
| **Quản lý trực tiếp / Trưởng phòng** | Kế hoạch hội nhập phòng ban; duyệt nghỉ việc; phân công bàn giao |
| **Buddy** | Kèm nhân viên mới những tuần đầu |
| **Nhân viên mới** | Nộp hồ sơ, ký giấy tờ, tham gia định hướng, làm bài thu hoạch |
| **Nhân viên nghỉ việc** | Nộp đơn, bàn giao, hoàn trả, ký biên bản |
| **Đào tạo (L&D)** | Buổi đào tạo hội nhập, bài test |
| **Thanh tra** | Xử lý phản ánh sai quy trình |

## 4. Phạm vi

### In-scope V1

| Module | Phạm vi |
|---|---|
| **M1 Onboarding** | Mẫu và hồ sơ onboarding · checklist đa bên · ticket back-office tự sinh · cổng cho nhân viên mới (nộp hồ sơ, đọc thông tin, xác nhận) · OCR + AI check · đối chiếu bản cứng · thư và nhắc lịch · định hướng, đào tạo hội nhập, bài thu hoạch · kế hoạch hội nhập phòng ban · bảng theo dõi của HR · no-show |
| **M2 Offboarding** | Đơn nghỉ việc và duyệt · hồ sơ offboarding theo lý do nghỉ · bàn giao công việc · hoàn trả tài sản · thu hồi quyền · xác nhận công nợ (clearance) · bộ giấy tờ nghỉ việc · gom đầu vào quyết toán · exit interview · bảng theo dõi |
| **M3 Ticket** | Dùng lại nền tảng duyệt của spec v2.0 · bổ sung loại **ticket thực hiện** cho back-office |
| **M4 Thanh tra** | Giữ nguyên UC-08 · bổ sung loại phản ánh liên quan onboarding/offboarding |

### Out-of-scope V1

- Tuyển dụng (match CV–JD, phỏng vấn, offer): cụm khác.
- Assistant chat cho nhân viên: đã bỏ ở buổi họp 15/11.
- Kiểm tra lý lịch trên mạng xã hội: chờ Pháp chế (Q-05).
- Tính lương, tính trợ cấp, nộp hồ sơ BHXH: thuộc Payroll/C&B; hệ thống chỉ gom đầu vào và theo dõi hạn.
- Ký số có giá trị pháp lý: V1 chỉ theo dõi trạng thái ký và lưu bản đã ký; tích hợp nhà cung cấp chữ ký số ở giai đoạn sau (Q-08).
- Quản lý kho tài sản: V1 chỉ có Sổ cấp phát theo nhân viên, không thay hệ thống quản lý tài sản.
- Nội dung khoá học hội nhập: do LMS / Training Course Studio cung cấp; ở đây chỉ gán và ghi nhận kết quả.

## 5. Tính năng chính

| Module | Tính năng | Chi tiết |
|---|---|---|
| M1 | 15 tính năng `F-ONB-01…15` | [onboarding/01-requirements.md](onboarding/01-requirements.md) |
| M1 | Danh mục đầu việc theo từng bên | [onboarding/02-checklist-catalog.md](onboarding/02-checklist-catalog.md) |
| M1 | OCR và AI kiểm tra hồ sơ | [onboarding/03-ocr-ai-check.md](onboarding/03-ocr-ai-check.md) |
| M2 | 12 tính năng `F-OFB-01…12` | [offboarding/01-requirements.md](offboarding/01-requirements.md) |
| M3 | Nền tảng duyệt, ticket thực hiện | [ticket/README.md](ticket/README.md) |
| M4 | Thanh tra | [infringement/README.md](infringement/README.md) |

## 6. Lộ trình đề xuất

| Giai đoạn | Nội dung | Lý do xếp thứ tự |
|---|---|---|
| **P1** | Engine Hồ sơ – Mẫu – Đầu việc · Onboarding lõi (F-ONB-01…04, 08, 13) · ticket thực hiện | Giải quyết nỗi đau lớn nhất: điều phối đa bên |
| **P2** | Cổng nhân viên mới · OCR + AI check · đối chiếu bản cứng (F-ONB-05…07) | Phụ thuộc quyết định về ngưỡng tin cậy và pháp lý dữ liệu cá nhân |
| **P3** | Định hướng, bài thu hoạch, kế hoạch hội nhập phòng ban (F-ONB-09…12, 14, 15) | Cần LMS / Training Course Studio |
| **P4** | Offboarding (F-OFB-01…12) | Dùng lại engine và Sổ cấp phát đã có dữ liệu từ P1 |
| **P5** | Tích hợp: chữ ký số, hệ thống tài sản, IAM, Payroll | Tuỳ hạ tầng |

Ticket (M3) và Thanh tra (M4) đi theo lộ trình riêng đã có.

## 7. Phụ thuộc

| Phụ thuộc | Cần cho | Nếu chưa có |
|---|---|---|
| Nền tảng ticket (luồng duyệt, SLA, audit log) | Ticket thực hiện, duyệt đơn nghỉ việc | Không làm được P1 |
| Hồ sơ nhân sự (master data nhân viên, sơ đồ tổ chức) | Người duyệt, quản lý trực tiếp, phòng ban | Nhập tay tạm |
| Dữ liệu offer từ tuyển dụng (eHiring?) | Khởi tạo hồ sơ onboarding tự động | HR tạo thủ công |
| Dịch vụ OCR / mô hình AI | F-ONB-06, 07 | Lùi P2 |
| Email / thông báo | Thư onboarding, nhắc hạn | Không làm được P1 |
| LMS | Khoá hội nhập, bài test | Ghi nhận thủ công |
| Payroll | Quyết toán | Xuất file |

## 8. Rủi ro

| # | Rủi ro | Mức | Giảm thiểu |
|---|---|---|---|
| R1 | Xử lý giấy tờ tuỳ thân, sức khoẻ, lý lịch sai quy định dữ liệu cá nhân | Cao | Pháp chế rà trước P2; đồng ý rõ ràng của nhân viên; che dữ liệu nhạy cảm trước khi gửi AI (AI-5) |
| R2 | OCR sai nhưng được tin | Cao | Ngưỡng tin cậy; trường dưới ngưỡng không tự điền; HR xác nhận trường định danh |
| R3 | Back-office không dùng hệ thống, vẫn làm qua chat | Cao | Ticket là kênh duy nhất được tính SLA; báo cáo trễ hạn theo bộ phận |
| R4 | Mẫu onboarding quá nhiều biến thể | Trung bình | Mẫu gốc + phần bổ sung theo vị trí/địa điểm |
| R5 | Thu hồi quyền quá sớm hoặc quá muộn | Cao | Thu hồi theo lịch gắn với ngày làm việc cuối; đổi ngày thì lịch đổi theo |
| R6 | AI soạn thư, văn bản sai thông tin | Trung bình | Dữ liệu điền bằng code từ mẫu; AI chỉ chỉnh câu chữ; HR bấm gửi |
| R7 | Trùng chức năng với công cụ sẵn có (eHiring, ViVi, hệ thống tài sản) | Trung bình | Chốt ranh giới ở Q-02, Q-09 |

## 9. Điều kiện để chốt PRD

Trả lời các câu hỏi mức **Chặn** trong [open-questions.md](open-questions.md).
