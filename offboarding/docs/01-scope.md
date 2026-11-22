# Scope V1 — Offboarding

> Design status: TARGET V1
>
> Implementation status: PROTOTYPE ONLY

Product name in the interface: **HRM · Offboarding** (module M2 của HRM; dùng chung engine process, Sổ cấp phát, nền tảng ticket với Onboarding).

## Problem

HR cần một nơi duy nhất để, từ khi có sự kiện nghỉ việc tới khi đóng hồ sơ:

- tính ngày làm việc cuối (LWD) đúng thời hạn báo trước theo loại hợp đồng và lý do nghỉ;
- lập kế hoạch offboarding theo LWD cho một người hoặc một đợt (hết hạn hợp đồng, cắt giảm);
- giao bàn giao công việc, thu hồi tài sản, khoá tài khoản, clearance cho đúng bên, có hạn và có bằng chứng;
- biết việc nào sắp đến hạn, quá hạn trước LWD và trước hạn thanh toán 14 ngày làm việc;
- cho người nghỉ và người nhận bàn giao biết việc của mình;
- gom đầu vào quyết toán, phát hành giấy tờ, đóng hồ sơ có hoặc không có tồn đọng.

Đây không phải hệ thống tính lương, nộp hồ sơ BHXH, kỷ luật sa thải hay kho tài sản. Offboarding chỉ gom đầu vào và theo dõi hạn.

| Ai | Vấn đề hiện tại | Hệ quả |
|---|---|---|
| HR | Theo dõi bằng Excel; LWD tính tay; không biết bên nào chưa xác nhận | Sai thời hạn báo trước, trễ hạn thanh toán |
| IT, Hành chính, An ninh | Không có lịch thu hồi gắn LWD | Tài khoản còn mở sau LWD |
| Kế toán, L&D | Clearance qua email, im lặng bị hiểu là "không tồn" | Thất thoát tạm ứng, cam kết đào tạo |
| Quản lý, người nhận bàn giao | Bàn giao miệng, không xác nhận từng hạng mục | Mất việc, mất quyền truy cập hệ thống |
| Người nghỉ | Không biết phải làm gì, nộp gì, gặp ai ngày cuối | Trải nghiệm kém, khiếu nại |

**Hồ sơ offboarding (process)** ghi: kiểu (một người / nhiều người), lý do nghỉ, LWD, trạng thái, người nghỉ, chặng theo LWD, checklist chuẩn bị, tài liệu.

**Người nghỉ** ghi: loại hợp đồng, ngày nộp đơn, thời hạn báo trước, LWD sớm nhất, quản lý, nguồn (đơn đã duyệt, quản lý đề xuất, nhập tay).

**Bàn giao** ghi: hạng mục, người nhận, trạng thái (chờ xác nhận, đang hỏi lại, đã nhận, trả lại), buổi chuyển giao.

**Thu hồi** ghi: tài sản từ Sổ cấp phát, tình trạng khi nhận, tài khoản và giờ khoá theo LWD, chuyển tiếp email (có thời hạn).

**Clearance** ghi: bộ phận, "không tồn" hoặc khoản tồn kèm căn cứ. **Quyết toán** ghi: công đến LWD, phép chưa nghỉ, khoản khấu trừ đã xác nhận — số do code tính.

## Target V1 goals

| ID | Goal | Chỉ số | Đích |
|---|---|---|---|
| GO1 | Không còn quyền truy cập sau LWD | % tài khoản khoá đúng cuối ngày LWD | 100% |
| GO2 | Thu hồi đủ | % hạng mục Sổ cấp phát được trả hoặc ghi tồn tại LWD | ≥ 98% |
| GO3 | Thanh toán đúng hạn luật định | % hồ sơ chuyển đầu vào quyết toán trong 14 ngày làm việc | 100% |
| GO4 | Bàn giao được xác nhận | % hồ sơ có xác nhận bàn giao của quản lý trước LWD | ≥ 95% |
| GO5 | Không việc nào bị quên | % việc, kết quả cần đạt xong đúng hạn | ≥ 90% |

The target V1 supports:

- Đơn nghỉ việc, tính LWD sớm nhất theo hợp đồng (BR-OFB-01, 02), luồng duyệt trên nền tảng ticket, rút đơn.
- Hồ sơ offboarding một / nhiều người theo LWD và lý do nghỉ; chặng sinh từ mẫu theo lý do; checklist chuẩn bị; chỉ định, ticket tuỳ chỉnh, kết quả cần đạt (cùng engine với Onboarding).
- Bàn giao công việc có xác nhận từng hạng mục; thu hồi tài sản từ Sổ cấp phát; lịch khoá tài khoản theo LWD; clearance không mặc định "không tồn".
- Trạng thái thời gian và quá hạn do hệ thống tính; hạn thanh toán LWD + 14 ngày làm việc.
- Cổng nghỉ việc cho người nghỉ, màn nhận bàn giao cho người nhận, màn tiến độ chung theo vai trò.
- Đầu vào quyết toán, bộ giấy tờ nghỉ việc, exit interview ẩn danh, đóng hồ sơ có tồn đọng.

## Non-goals

V1 does **not** include:

- Quyết định kỷ luật sa thải (quy trình riêng; offboarding chỉ nhận kết quả).
- Tính lương, trợ cấp thôi việc; nộp hồ sơ BHXH lên cơ quan bảo hiểm.
- Thu hồi quyền tự động trên hệ thống IT (V1 qua ticket).
- Chữ ký số có giá trị pháp lý (Q-08); đánh giá "có tuyển lại không" (Q-12).
- AI tính con số quyết toán, duyệt đơn, xác nhận clearance (AI-1, AI-2).

## Pending design decisions

Tám quyết định HR nêu ngày 18/11/2026 **chưa chốt**; tài liệu này mô tả chúng là OPEN, chưa đưa vào backlog V1.

| ID | Quyết định đề xuất | Ảnh hưởng | Câu hỏi còn mở |
|---|---|---|---|
| D-OFB-01 | Bước trước: ticket đề xuất nghỉ do nhân viên **hoặc quản lý** tạo; duyệt xong sinh hồ sơ offboarding | Mở rộng F-OFB-01 | Người nghỉ thấy đề xuất do quản lý tạo từ lúc nào |
| D-OFB-02 | HR tạo hồ sơ và giao back-office như onboarding | Đã có trong prototype | — |
| D-OFB-03 | Giấy tờ cần ký bản cứng: xuất, ký, tải lại làm bằng chứng | Mở rộng F-OFB-08 | Giấy tờ nào cần bản cứng; xác nhận điện tử hai bên có đủ không |
| D-OFB-04 | Nội dung bàn giao dự án là mật; HRM chỉ ghi kết quả, người nhận xác minh | Đổi F-OFB-03, màn nhận bàn giao | Giữ link hay chỉ mã; có hiện tên hạng mục; bỏ gợi ý từ Jira/Teams/Outlook không |
| D-OFB-05 | Thanh toán phép, ngày còn lại theo form chính sách cấu hình, gọi Payroll API bên ngoài | Trái NFR-INT-01 (V1 dùng file) | V1 hay P5; hệ thống Payroll nào; cấp duyệt |
| D-OFB-06 | Hoàn trả tài sản cần bằng chứng của cả người nghỉ và bên nhận (IT, HR, bảo vệ) | Mở rộng F-OFB-04 | Bằng chứng là ảnh, chữ ký hay xác nhận điện tử |
| D-OFB-07 | AI-agent đọc tiến độ và hướng dẫn việc tiếp theo: giờ, nơi, gặp ai, làm gì | F-OFB-23 mới | Trái BR-COM-04 (Q-27) |
| D-OFB-08 | Hệ thống kiểm tra thời gian, hiện quá hạn ở từng bước | F-OFB-19 — đã đưa vào V1 | Ngưỡng Sắp đến hạn; ngày làm việc hay giờ làm việc; quá hạn có chặn đóng hồ sơ không |

## Current prototype

| Component | Reality |
|---|---|
| Frontend | Prototype HTML tĩnh: [module theo vai trò](../prototype/module/index.html) gồm HR (danh sách hồ sơ theo LWD, màn soạn), cổng nghỉ việc, nhận bàn giao, tiến độ chung. Đồng hồ demo cố định (HR 17/11/2026, tiến độ chung 18/11/2026) |
| Frontend React | `hrm/src/hrm-web`: các màn ver-2 dựng bằng React; dữ liệu mẫu. Xem [04-information-architecture.md](04-information-architecture.md#hiện-thực-react-hrm-web) |
| Backend | Chưa có |
| Database | Chưa có; [05-data-model.md](05-data-model.md) là thiết kế |
| Auth | Chưa có; vai trò chọn bằng dropdown |
| Payroll, Email, OCR, AI | Giả lập trong trang |
| Lệch với quyết định đang chờ | Màn nhận bàn giao hiện link tài liệu, tên hệ thống, gợi ý từ Jira/Teams/Outlook — có thể trái D-OFB-04 |

## Target V1 architecture

```text
Web frontend (HR, người nghỉ, người nhận, quản lý, back-office)
    → HTTPS / REST / JSON
HRM backend (module Offboarding + engine process + Ticket M3 + Sổ cấp phát + dịch vụ dùng chung)
    → Cơ sở dữ liệu quan hệ (schema hrm)
    → Lưu trữ tệp đã mã hoá (giấy tờ, bằng chứng)
    → Email, Teams · Payroll (file ở V1) · AI qua AI Gateway
```

Kiến trúc dùng chung với Onboarding; quyết định kiến trúc ở [arc42 mục 9](architecture/arc42/09-architecture-decisions.md).
