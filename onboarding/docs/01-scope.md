# Scope V1 — Onboarding

> Design status: TARGET V1
>
> Implementation status: PROTOTYPE ONLY

Product name in the interface: **HRM · Onboarding** (module M1 của HRM).

## Problem

HR Onboarding cần một nơi duy nhất để:

- lập kế hoạch onboarding theo giờ, theo chặng cho một người hoặc một đợt nhiều người cùng ngày đi làm (D0);
- giao từng chặng cho đúng phòng ban hoặc đúng người, và biết sớm ai đã nhận, ai từ chối;
- biết việc nào sắp đến hạn, việc nào quá hạn trước ngày đầu, không phải nhắc thủ công;
- cho người mới biết nộp gì, đến đâu, gặp ai, mang gì;
- nhận và kiểm tra hồ sơ giấy tờ có OCR, AI kiểm tra, đối chiếu bản gốc;
- có bằng chứng ai làm gì, lúc nào, tài liệu nào do ai (hoặc AI) soạn.

Đây không phải hệ thống tuyển dụng, tính lương, quản lý kho tài sản hay LMS. Onboarding nhận dữ liệu offer và chỉ tạo nhắc đánh giá thử việc.

| Ai | Vấn đề hiện tại | Hệ quả |
|---|---|---|
| HR Onboarding | Điều phối 4–6 bộ phận qua email, chat, Excel; mỗi người một file dù cùng đợt | Không biết việc trễ cho tới ngày đầu; làm lặp |
| Back-office (IT, Hành chính, An ninh, C&B) | Yêu cầu rời rạc, thiếu cấu hình, không có cách nhận/từ chối chính thức | Làm sai, làm muộn |
| Người hỗ trợ cụ thể | Được giao miệng, không ai kiểm tra lịch rảnh | Trùng lịch, phát hiện sát ngày |
| Quản lý trực tiếp | Không có khung hội nhập | Ngày đầu người mới ngồi chờ |
| Người mới | Không biết nộp gì, đến đâu, gặp ai | Trải nghiệm kém |
| HR Admin | Nhập tay, đối chiếu bằng mắt | Sai thông tin định danh |

**Process onboarding** ghi: tên đợt, kiểu (một người / nhiều người), D0, trạng thái (Nháp, Đang chạy, Hoàn tất), danh sách người mới, chặng, checklist chuẩn bị, thư viện tài liệu.

**Chặng** ghi: tên, nhóm (Trước ngày đầu, Ngày đầu, Tuần đầu), ngày tương đối D±n, giờ bắt đầu/kết thúc hoặc hạn, địa điểm, việc người mới cần làm, phụ trách (phòng ban hoặc người), giá trị khác nhau theo người, kết quả cần đạt, tài liệu.

**Hồ sơ onboarding** (một cho mỗi người mới) ghi: thông tin người mới, quản lý trực tiếp, giấy tờ, thư đã gửi, trạng thái sẵn sàng D-1, log.

**Kết quả cần đạt** ghi: nội dung, bên được giao, người đánh done, vai trò, thời điểm; với việc của người mới thì ghi xác nhận của từng người.

## Target V1 goals

| ID | Goal | Chỉ số | Đích |
|---|---|---|---|
| G1 | Người mới sẵn sàng ngay ngày đầu | % người mới có đủ máy, tài khoản, thẻ trước 09:00 D0 | ≥ 95% |
| G2 | Hồ sơ đầy đủ, đúng | % hồ sơ đủ giấy tờ bắt buộc tại D+7 | ≥ 90% |
| G3 | Giảm nhập tay | % trường OCR không phải sửa | ≥ 80% |
| G4 | Không việc nào bị quên | % việc, kết quả cần đạt xong đúng hạn | ≥ 90% |
| G7 | Biết sớm ai không nhận việc | % chặng có người phụ trách đã chấp nhận trước D-3 | ≥ 95% |
| G8 | Lập kế hoạch nhanh | Thời gian lập và phát hành một đợt 5 người | ≤ 30 phút |

The target V1 supports:

- Process onboarding một người / nhiều người; timeline chặng theo D0; khác nhau theo người; checklist chuẩn bị có người thực hiện (P1).
- Chỉ định phòng ban hoặc người theo lịch rảnh; ticket chấp nhận/từ chối; tạo ticket tuỳ chỉnh (mẫu, AI tổng hợp, kèm email); kết quả cần đạt theo chặng (P1).
- Trạng thái thời gian do hệ thống tính (Đúng hạn, Sắp đến hạn, Quá hạn, Xong đúng hạn, Xong trễ); nhắc, leo thang; bảng theo dõi HR, mức sẵn sàng D-1 (P1).
- Hộp ticket cho back-office và người hỗ trợ: chấp nhận, từ chối, phân công trong phòng, đánh done, ghi mã tài sản (P1, dùng nền tảng ticket M3).
- Cổng người mới: việc tiếp theo, nộp hồ sơ, policy, lịch; màn theo dõi chung nhiều bên (P2).
- OCR, AI kiểm tra, đối chiếu bản cứng (P2).
- Định hướng, bài thu hoạch, kế hoạch hội nhập phòng ban, theo dõi ký (P3).
- AI soạn nháp thư, ticket, tóm tắt tài liệu, tách việc (P1); trợ lý nhập liệu và kế hoạch (P2, chờ Q-27).

## Non-goals

V1 does **not** include:

- Offer, đàm phán lương, tuyển dụng — chỉ nhận dữ liệu offer (Q-02).
- Cấp quyền tự động trên hệ thống IT, quản lý kho tài sản — V1 qua ticket và Sổ cấp phát (Q-09).
- Đọc lịch rảnh trực tiếp từ Outlook/Teams — V1 dùng lịch nhập trong HRM (Q-28).
- Tự động gửi thư, tự động duyệt, tự động xác nhận hồ sơ hợp lệ (AI-1).
- AI tính con số: ngày, hạn, trạng thái thời gian do code tính (AI-2).
- Kiểm tra lý lịch trên mạng (Q-05); chữ ký số có giá trị pháp lý (Q-08).
- Soạn nội dung khoá học hội nhập (LMS / Training Course Studio, Q-16); đánh giá thử việc (ticket riêng).
- Ứng dụng di động riêng — cổng người mới là web responsive.

## Current prototype

| Component | Reality |
|---|---|
| Frontend | Prototype HTML tĩnh, dữ liệu mẫu trong trình duyệt: [module theo vai trò](../prototype/module/index.html) gồm HR, theo dõi chung, cổng người mới, hộp ticket back-office. Đồng hồ demo cố định 17/11/2026 |
| Backend | Chưa có |
| Database | Chưa có; mô hình ở [05-data-model.md](05-data-model.md) là thiết kế |
| Auth | Chưa có; vai trò chọn bằng dropdown "Xem với vai trò" |
| Frontend React | `hrm/src/hrm-web`: các màn ver-2 dựng bằng React 19, Tailwind v4, shadcn; dữ liệu mẫu, đồng hồ demo như prototype. Xem [04-information-architecture.md](04-information-architecture.md#hiện-thực-react-hrm-web) |
| Ticket (M3) | Prototype riêng ở `hrm/ticket`; chưa có loại ticket thực hiện onboarding |
| Email, OCR, AI | Giả lập trong trang; không gửi email, không gọi OCR/AI thật |

## Target V1 architecture

```text
Web frontend (HR, back-office, quản lý, cổng người mới)
    → HTTPS / REST / JSON
HRM backend (module Onboarding + nền tảng Ticket M3 + dịch vụ dùng chung)
    → Cơ sở dữ liệu quan hệ (schema hrm)
    → Lưu trữ tệp đã mã hoá (ảnh giấy tờ, tài liệu)
    → Dịch vụ OCR / AI (qua lớp che dữ liệu)
    → Email, Teams (thông báo)
```

Prototype chỉ chứng minh luồng và giao diện; mọi phân quyền, tính hạn, trạng thái thời gian ở mục tiêu V1 do backend thực hiện. Stack đã chốt 22/11/2026: ASP.NET Core API + React, PostgreSQL, một người phát triển; xem [ADR-001, 002, 004, 013–017](architecture/arc42/09-architecture-decisions.md).
