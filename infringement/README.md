# M4 — Vi phạm, giải trình công (Thanh tra): nối với cụm nghiệp vụ quản lý HR

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.1 · 17/11/2026

[← Back to README](../README.md)

Tài liệu này **không** viết lại UC-08. Nguồn gốc: [uc-08-infringement-handling.md](./uc-08-infringement-handling.md).

"Thanh tra" ở đây là bên độc lập **trong công ty**, kiểm tra việc thực hiện quy trình. Không phải thanh tra lao động của Nhà nước.

## 1. Tóm tắt UC-08

| Item | Content |
|---|---|
| Scenario | A late-arrival explanation ticket the manager forgot to approve → the pay period is locked → the employee's salary is deducted → reported to Inspection |
| Luồng | 11 bước: phản ánh → phân loại → thụ lý → khoá chứng cứ → đối soát → yêu cầu giải trình → kết luận → kiến nghị → quyết định → khắc phục → đóng |
| Reconciliation | Table D1…D12, timeline with evidence links |
| User story | US-T01…US-T07 |
| Business rule | BR-09…BR-13 |
| Phân vai | AI và code tổng hợp, đối soát, soạn nháp · **Thanh tra viên kết luận** · **Người có thẩm quyền quyết định** |

## 2. Liên kết với các module khác

| From module | Types of violation that may arise | Evidence the system provides to Inspection |
|---|---|---|
| Ticket (M3) | Ticket treo quá hạn, duyệt sai thẩm quyền, chốt kỳ khi còn ticket chờ | Log SLA, log duyệt, log chốt kỳ (như UC-08) |
| Onboarding (M1) | Nhân viên làm việc khi chưa ký hợp đồng · công ty giữ bản gốc giấy tờ · cấp quyền vượt vị trí · xem giấy tờ cá nhân không đúng quyền | Trạng thái ký, bản ghi "đã trả bản gốc", Sổ cấp phát, log truy cập giấy tờ |
| Offboarding (M2) | Tài khoản còn mở sau LWD · quyết toán quá hạn · chậm trả sổ BHXH, giấy tờ · khấu trừ không có căn cứ | Lịch thu hồi và thời điểm thực hiện, hạn quyết toán, clearance kèm chứng từ |

## 3. Cần bổ sung

| # | Addition | Description |
|---|---|---|
| I-01 | Loại phản ánh mới | "Onboarding", "Offboarding / quyết toán", "Dữ liệu cá nhân" bên cạnh "Giải trình công" |
| I-02 | Nút "Phản ánh" trên hồ sơ | Nhân viên phản ánh từ hồ sơ onboarding/offboarding của mình; tự gắn hồ sơ liên quan (tương tự US-T01) |
| I-03 | Bảng đối soát theo loại | Mỗi loại phản ánh có bộ câu hỏi đối soát riêng, cùng cấu trúc D1…D12 |
| I-04 | Người đã nghỉ việc vẫn phản ánh được | Kênh cho người không còn tài khoản (liên quan E7 của UC-08) — cần chốt (Q-13) |

## 4. Nguyên tắc giữ nguyên

- AI không kết luận ai sai, không đề xuất mức xử lý.
- Kết luận do thanh tra viên ký; kiến nghị do Trưởng Thanh tra ký (BR-12).
- Thanh tra không sửa dữ liệu; khắc phục qua phiếu điều chỉnh (BR-10).
- Code chặn giao vụ khi có xung đột lợi ích.
