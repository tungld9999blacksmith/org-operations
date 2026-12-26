# M1 — Onboarding: OCR và AI kiểm tra hồ sơ

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.1 · 17/11/2026

[← Về README](../README.md) · [Requirements](01-requirements.md) · Feature: F-ONB-06, F-ONB-07 · Rule: `BR-DOC-*` trong [business-rules.md](../requirements/business-rules.md)

Nguồn: mindmap nhánh **Thủ tục** (Nhập liệu và trích xuất; Đối chiếu và xác minh), biên bản họp 15/11 mục 5.

## 1. Mục tiêu

1. Nhân viên mới nộp giấy tờ một lần, không phải gõ lại thông tin.
2. HR Admin chỉ rà chỗ hệ thống không chắc, không nhập tay toàn bộ.
3. Phát hiện sớm hồ sơ thiếu, hết hạn, bất nhất, hoặc bản cứng khác bản mềm.

Hệ thống **không** kết luận giấy tờ là giả. Hệ thống chỉ nêu dấu hiệu cần người kiểm tra.

## 2. Danh mục giấy tờ

Danh mục đề xuất, cần HR và Pháp chế chốt (Q-04). "Giữ bản gốc: Không" theo BR-DOC-06.

| Mã | Giấy tờ | Bắt buộc | Được nợ | Trường trích xuất chính | Giữ bản gốc |
|---|---|---|---|---|---|
| DOC-01 | CCCD / Căn cước | Có | Không | Số, họ tên, ngày sinh, giới tính, quê quán, nơi thường trú, ngày cấp, ngày hết hạn | Không |
| DOC-02 | Sơ yếu lý lịch | Có | Có | Họ tên, ngày sinh, địa chỉ, quá trình học tập, công tác, thân nhân | Có (bản nộp) |
| DOC-03 | Bằng cấp cao nhất | Có | Có | Họ tên, ngày sinh, trường, ngành, xếp loại, năm tốt nghiệp, số hiệu bằng | Không |
| DOC-04 | Chứng chỉ theo yêu cầu vị trí | Theo vị trí | Có | Tên chứng chỉ, nơi cấp, ngày cấp, ngày hết hạn | Không |
| DOC-05 | Giấy khai sinh | Có | Có | Họ tên, ngày sinh, nơi sinh, cha, mẹ | Không |
| DOC-06 | Giấy khám sức khoẻ | Có | Có | Ngày khám, nơi khám, kết luận đủ sức khoẻ (**không** trích chi tiết bệnh lý) | Có (bản nộp) |
| DOC-07 | Ảnh thẻ | Có | Không | — (kiểm tra kích thước, nền) | — |
| DOC-08 | Sổ BHXH / mã số BHXH | Nếu đã có | Có | Mã số BHXH, họ tên | Theo quy định BHXH |
| DOC-09 | Mã số thuế cá nhân | Nếu đã có | Có | Mã số thuế | — |
| DOC-10 | Thông tin tài khoản ngân hàng | Có | Có | Số tài khoản, ngân hàng, chủ tài khoản | — |
| DOC-11 | Quyết định thôi việc nơi cũ | Theo vị trí | Có | Đơn vị, ngày thôi việc | Không |
| DOC-12 | Giấy tờ người phụ thuộc | Nếu đăng ký giảm trừ | Có | Họ tên, quan hệ, ngày sinh, số định danh | Không |

## 3. Luồng xử lý

```mermaid
flowchart TD
    A["Nhân viên tải ảnh / PDF"] --> B{"Chất lượng ảnh đạt?"}
    B -- "Không" --> A1["Yêu cầu chụp lại, nêu lý do"]
    B -- "Đạt" --> C["AI phân loại giấy tờ"]
    C --> D{"Đúng loại đang yêu cầu?"}
    D -- "Không" --> D1["Hỏi lại nhân viên:<br/>chuyển sang đúng mục?"]
    D -- "Đúng" --> E["OCR trích xuất trường<br/>+ độ tin cậy từng trường"]
    E --> F{"Độ tin cậy ≥ ngưỡng?"}
    F -- "Có" --> G["Tự điền, nhãn 'AI gợi ý'"]
    F -- "Không" --> H["Để trống, hiện gợi ý<br/>+ ảnh vùng tương ứng"]
    G --> I["Nhân viên xem, sửa, gửi"]
    H --> I
    I --> J["Code: kiểm tra đầy đủ,<br/>hạn, định dạng, so khớp chéo"]
    J --> K["AI: tóm tắt các điểm<br/>cần HR xem"]
    K --> L["HR Admin rà, xác nhận<br/>từng trường dưới ngưỡng"]
    L --> M{"Chấp nhận?"}
    M -- "Cần bổ sung" --> A
    M -- "Chấp nhận" --> N["Ghi vào hồ sơ nhân sự"]
    N --> O["D0: đối chiếu bản cứng"]
    O --> P{"Khớp?"}
    P -- "Khớp" --> Q["Đã đối chiếu bản gốc"]
    P -- "Lệch" --> R["Quét lại bản cứng,<br/>ghi chênh lệch, HR quyết"]
```

## 4. Các lớp kiểm tra

| # | Kiểm tra | Ai làm | Ví dụ | Kết quả |
|---|---|---|---|---|
| C1 | Chất lượng ảnh: mờ, loá, cắt góc, nghiêng | AI | Ảnh CCCD mất góc phải | Yêu cầu chụp lại |
| C2 | Phân loại giấy tờ | AI | Tải bằng lái vào mục CCCD | Hỏi lại nhân viên |
| C3 | Trích xuất trường | AI (OCR) | Số CCCD, ngày sinh | Giá trị + độ tin cậy |
| C4 | Định dạng | Code | Số CCCD 12 chữ số; ngày hợp lệ | Lỗi định dạng |
| C5 | Hạn hiệu lực | Code | CCCD hết hạn trong 60 ngày; giấy khám sức khoẻ quá 6 tháng | Cờ "Sắp/đã hết hạn" |
| C6 | Đầy đủ | Code | Thiếu bằng cấp, chưa chọn "bổ sung sau" | Cờ "Thiếu" |
| C7 | Nhất quán giữa các giấy tờ | Code so khớp, AI giải thích | Ngày sinh trên CCCD ≠ trên bằng; tên khác dấu | Cờ "Bất nhất", chỉ rõ hai nguồn |
| C8 | Nhất quán với dữ liệu tuyển dụng | Code | Trường, năm tốt nghiệp khác CV đã nộp | Cờ "Khác hồ sơ ứng tuyển" |
| C9 | Dấu hiệu bất thường trên ảnh | AI | Vùng chữ khác phông, có dấu chỉnh sửa | Cờ "Cần kiểm tra bản gốc" — **không** ghi "giả mạo" |
| C10 | Đối chiếu bản cứng – bản mềm | HR Admin; AI hỗ trợ so bản quét lại | Bản gốc có ngày cấp khác bản đã nộp | "Đã đối chiếu" hoặc ghi chênh lệch |
| C11 | Thay đổi thông tin về sau | Code + HR | Nhân viên đổi CCCD, đổi địa chỉ | Rà trước khi cập nhật, lưu lịch sử |

## 5. Ngưỡng tin cậy

Ngưỡng là tham số cấu hình, giá trị cần chốt sau khi thử trên mẫu giấy tờ thật (Q-06).

| Nhóm trường | Ví dụ | Xử lý |
|---|---|---|
| **Định danh** | Số CCCD, họ tên, ngày sinh, số tài khoản, mã số thuế, mã BHXH | Dù độ tin cậy cao, **HR Admin vẫn phải xác nhận** (BR-DOC-03) |
| **Thông thường** | Địa chỉ, trường, ngành, nơi cấp | ≥ ngưỡng: tự điền · dưới ngưỡng: để trống kèm gợi ý |
| **Văn bản tự do** | Quá trình công tác trong sơ yếu lý lịch | Không tự điền; lưu kèm ảnh để tra cứu |

## 6. Màn hình cần có (đầu vào cho bước 2 — IA)

| Màn hình | Người dùng | Nội dung chính |
|---|---|---|
| Nộp hồ sơ | Nhân viên mới | Danh sách giấy tờ, trạng thái từng loại, tải lên, xem và sửa thông tin trích xuất |
| Kiểm tra hồ sơ | HR Admin | Trái: ảnh giấy tờ, tô vùng trường đang chọn · Phải: trường, giá trị, độ tin cậy, nút Xác nhận/Sửa · Trên: bảng cờ |
| Đối chiếu bản gốc | HR Admin | Danh sách giấy tờ cần đối chiếu D0, đánh dấu từng loại, ghi "đã trả bản gốc" |
| Bảng hồ sơ thiếu | HR | Nhân viên còn nợ giấy tờ, hạn, số lần đã nhắc |

AI panel theo rule [CLAUDE.md](../CLAUDE.md) mục 7: nền sapphire tint, viền `--hrm-sapphire-stroke`, ghi "Gợi ý của AI", có Áp dụng / Bỏ qua.

## 7. Dữ liệu và bảo mật

- Ảnh giấy tờ lưu mã hoá; chỉ nhân viên đó, HR Admin, và C&B (giấy tờ C&B cần) xem được.
- Giấy khám sức khoẻ: chỉ trích ngày khám, nơi khám, kết luận đủ/không đủ sức khoẻ. Không gửi phần bệnh lý cho AI (AI-5).
- Lưu vết: ai tải, ai xem, ai sửa trường nào, giá trị OCR ban đầu và giá trị cuối.
- Ứng viên không nhận việc: xoá hoặc lưu theo thời hạn quy định (Q-07).
- Chi tiết: `NFR-SEC-*`, `NFR-PDP-*`, `NFR-AI-*` trong [non-functional-requirements.md](../requirements/non-functional-requirements.md).
