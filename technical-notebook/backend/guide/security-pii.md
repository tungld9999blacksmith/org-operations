# Bảo vệ dữ liệu cá nhân (PII) trong log, telemetry và AI

Tài liệu này thay thế bài "PII redaction" của EV Care. HRM xử lý dữ liệu nhân sự: họ tên, email, số điện thoại, CCCD, số tài khoản ngân hàng, hồ sơ sức khoẻ. Theo Luật 91/2025/QH15 và Nghị định 356/2025 (đã nêu trong [business-rules.md](../../../onboarding/docs/requirements/business-rules.md)), mọi chỗ ghi dữ liệu ra ngoài tiến trình phải được kiểm soát.

Tài liệu này là quy tắc cho developer. Pháp lý chi tiết do Pháp chế xác nhận (Q-14).

## 1. Dữ liệu nào là nhạy cảm

| Loại | Ví dụ | Ghi chú |
|---|---|---|
| Identity | full name, national ID (CCCD), passport number | National ID has 12 digits |
| Liên lạc | email, số điện thoại | |
| Tài chính | số tài khoản ngân hàng, mã số thuế | |
| Sức khoẻ | kết luận khám sức khoẻ | Chỉ lưu kết luận đủ/không đủ (BR-DOC-09); không gửi bệnh lý cho AI |
| Documents | national ID images, diplomas, CVs | Do not put their content into logs or telemetry |

## 2. Các chỗ dữ liệu có thể rò rỉ

| Chỗ | Biện pháp hiện có | Việc còn lại |
|---|---|---|
| Log `ILogger` | Log không ghi thân request | Rà soát từng log khi thêm; không log `command` hay `body` |
| Problem Details | Không trả stack trace; 500 chỉ nói "Lỗi hệ thống" | — |
| OpenTelemetry (trace, log, metric) | `EnableSensitiveData = false` cho AI; không đặt email vào span | Chưa có bộ lọc tự động ở collector |
| Mô hình AI | `MaskingChatClient` + `IDataMasker` (regex) | Chưa có từ điển tên, chưa chặn từ khoá sức khoẻ (Sprint 4) |
| Redis | Chỉ lưu cache tạm | Không cache dữ liệu cá nhân nếu không cần |
| Outbox payload | Quy tắc: chỉ id | Chưa triển khai, cần kiểm lại khi viết |
| Audit log | Ghi giá trị đã che (`***1234`) | Chưa triển khai (ENT-ONB-001 mục 13) |
| Cơ sở dữ liệu local | Dữ liệu thử đặt tên hư cấu | Không copy dữ liệu thật vào máy dev |

## 3. Bộ che dữ liệu

`RegexDataMasker` (`Platform/HRM.Platform.AI/Masking/RegexDataMasker.cs`):

| Mẫu | Kết quả |
|---|---|
| `nam.nguyen@example.vn` | `[EMAIL]` |
| `079202771941` (sequence of 9+ digits) | `[SỐ]` |
| `+84 966 826 205`, `0966826205` | `[ĐIỆN_THOẠI]` |

Hạn chế đã biết:

- Regex không nhận ra họ tên. Một tên người xuất hiện trong văn bản sẽ không bị che.
- Mẫu dài 9 chữ số có thể che nhầm mã khác. Đây là chủ ý: thà che nhầm còn hơn lọt.
- Chưa có bộ kiểm thử mẫu cho masker.

Trước khi tăng phạm vi AI, phải có bộ kiểm thử mẫu (AI-ONB-002 trong comment của lớp) và từ điển tên người.

Nguyên tắc: **che trước khi gửi, không gửi nếu không che được.** Interface `IDataMasker` trả `null` khi không che được; caller không được gửi chuỗi đó đi (`Shared/HRM.Platform.Abstractions/AI/IDataMasker.cs`).

## 4. Quy tắc cho developer

- **Không log dữ liệu cá nhân.** Log mã định danh nội bộ (`ProcessId`, `PersonId`) và mã lỗi. Không log email, họ tên, CCCD.
- **Không đưa dữ liệu cá nhân vào tên span, tên metric hay nhãn metric.** Nhãn metric có số lượng giá trị lớn sẽ làm nổ tổ hợp và lộ thông tin.
- **Không trả stack trace cho client.** `HrmExceptionHandler` đã làm; không thêm `Results.Problem(detail: ex.ToString())`.
- **Không đặt dữ liệu cá nhân trong URL.** Path và query đi vào access log và trace.
- **Không commit dữ liệu thật** vào test, seed hay tài liệu. Dùng dữ liệu hư cấu (xem mục 5).
- **Xoá theo thời hạn lưu.** Hồ sơ ứng viên không nhận việc được ẩn danh hoặc xoá theo thời hạn (BR-DOC-12, Q-07). Thời hạn chưa chốt; không tự chọn.

## 5. Dữ liệu thử

- Tên, email, CCCD trong test và seed phải là **hư cấu**. Ví dụ: `nam.nguyen@example.vn`, CCCD chuỗi giả tuân thủ định dạng.
- Dữ liệu mẫu nghiệp vụ phải đúng quy trình (nghỉ phép, onboarding…) nhưng không lấy từ hồ sơ thật.
- Nếu cần dữ liệu lớn để thử, sinh bằng công cụ có seed cố định (xem `tools/api_sync`, mục 12.2 của [CLAUDE.md](../../../CLAUDE.md)).

## 6. Bí mật

- Khoá API (`Ai:ApiKey`), mật khẩu, khoá Qdrant không đặt trong `appsettings` đã commit.
- Dùng biến môi trường hoặc user-secrets cho máy dev; biến môi trường hoặc secret store cho staging.
- Giá trị trong `docker-compose.infra.yml` và `launchSettings.json` là giá trị mặc định cho máy phát triển, không phải bí mật. Không dùng cho môi trường nào khác.
- Header giả lập `X-Dev-User-Id` chỉ hoạt động khi `ASPNETCORE_ENVIRONMENT=Development`. Ứng dụng từ chối khởi động nếu cấu hình này bật ở môi trường khác (`HrmAuthenticationExtensions`).

## 7. Kiểm tra trước khi merge

- Tìm email, số dài trong log mới: `git diff | grep -E "@|[0-9]{9,}"`.
- Với endpoint mới: kiểm tra response lỗi không chứa giá trị đầu vào nhạy cảm.
- Với tích hợp AI mới: kiểm tra input đi qua `IDataMasker`.
