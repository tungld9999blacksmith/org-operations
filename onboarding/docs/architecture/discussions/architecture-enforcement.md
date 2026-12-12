# Thảo luận: cơ chế kiểm soát kiến trúc

> Trạng thái: **Draft — để thảo luận, chưa quyết định.** Các quyết định liên quan đã ghi ở [ADR-023…030](../arc42/09-architecture-decisions.md). Tài liệu này trả lời câu hỏi: làm sao để các quy tắc đó được giữ lâu dài, không chỉ nằm trên giấy.

## 1. Vấn đề

ADR-023…029 đặt nhiều quy tắc ranh giới: module không đọc bảng của module khác, Domain không phụ thuộc EF Core, SDK chỉ nằm trong `HRM.Platform.*`, và các slice không gọi nhau. Nếu chỉ dựa vào quy ước và review, các quy tắc sẽ bị vi phạm dần khi code lớn lên. Với một người phát triển, không có người review thứ hai để bắt lỗi.

## 2. Các quy tắc cần kiểm soát

| Mã | Quy tắc | Nguồn | Compiler chặn được? |
|---|---|---|---|
| R1 | `Domain` không tham chiếu EF Core, ASP.NET, MediatR, Redis hay SDK | ADR-028 | Không (cần kiểm tra phụ thuộc) |
| R2 | Module A chỉ tham chiếu `Interfaces` của module B, không tham chiếu `Domain`, `Features`, `Infrastructure` của B | ADR-023, ADR-025 | Một phần (nhờ `internal`) |
| R3 | Chỉ `Interfaces` của module là `public` | ADR-023 | Có (`internal` mặc định) |
| R4 | `Features` không tham chiếu `Features` khác | src/README mục 3 | Không |
| R5 | SDK (AWS, StackExchange.Redis, Graph) chỉ tham chiếu trong `HRM.Platform.*` | ADR-024 | Có (phụ thuộc project) — nếu tách project; không nếu cùng project |
| R6 | Module không truy cập bảng của module khác (không khai báo cấu hình hoặc `DbSet` của bảng khác) | ADR-023 | Không |
| R7 | Repository của aggregate nội bộ là `internal` | ADR-023 | Có |
| R8 | Job chỉ gửi command qua `ISender`, không chứa nghiệp vụ | ADR-027 | Không |
| R9 | Frontend: feature không import feature khác; module không import module khác | `07-folder-structure` mục 1 | Không (cần ESLint) |
| R10 | Mỗi `operationId` có đúng một request và handler, tên khớp hợp đồng | ADR-014 | Không |

## 3. Các phương án

**A. Quy ước và review thủ công.** Chi phí thấp, không bảo đảm. Chỉ đủ cho giai đoạn rất đầu.

**B. `internal` mặc định cho mọi type ngoài `Interfaces`.** Mỗi module là một assembly, nên compiler chặn R2, R3, R7 mà không cần công cụ thêm. Vướng mắc: `Host/HRM.Api` phải gọi `Add<Module>Module()` và `Map<Module>Endpoints()`. Hai phương thức này nằm ngoài `Interfaces`, nên cần quyết định (xem câu hỏi Q1).

**C. Test kiến trúc bằng NetArchTest trong `HRM.ArchitectureTests`, chạy trong CI.** Kiểm được R1, R4, R5, R6 (theo heuristic), R7, R10. Là test thường nên dễ viết, dễ đọc, và có thể mở rộng khi có quy tắc mới.

**D. Roslyn analyzer tự viết.** Chính xác nhất, nhưng chi phí phát triển và bảo trì cao. Không phù hợp với V1.

**E. Tách project theo từng lớp (`Domain.csproj`, `Application.csproj`, …).** Compiler chặn được R1 và R5 ngay lập tức. Đổi lại là số project tăng nhiều, và ADR-018 đã chọn cách tổ chức theo thư mục. Nếu cân nhắc lại, phải sửa ADR-018.

**F. Frontend: ESLint `no-restricted-imports` hoặc `eslint-plugin-boundaries`.** Kiểm R9, rẻ và đủ dùng.

**G. Cổng CI bắt buộc.** `dotnet test` (gồm `HRM.ArchitectureTests`) và `npm run lint` phải đạt trước khi merge. Không có cổng này thì các phương án trên không có tác dụng.

## 4. Đề xuất để thảo luận

Kết hợp **B + C + F + G**, không làm D và E ở V1.

- B chặn sớm các vi phạm rẻ nhất (truy cập chéo, public thừa).
- C kiểm các quy tắc compiler không chặn được (SDK, Domain, bảng chéo heuristic).
- F kiểm ranh giới frontend.
- G biến quy tắc thành điều kiện bắt buộc.

Không có ngoại lệ (allowlist) trong test. Nếu cần ngoại lệ, phải viết ADR mới giải thích lý do.

## 5. Các câu hỏi cần chốt

- **Q1.** Đăng ký module (`Add<Module>Module()`, `Map<Module>Endpoints()`) là điểm public nằm ngoài `Interfaces` có được chấp nhận không? Đề xuất: cho phép đúng một class đăng ký công khai mỗi module (`<Module>Registration`), không lộ type nghiệp vụ nào.
- **Q2.** Mapper (ADR-028) viết tay hay dùng source generator (ví dụ Riok.Mapperly)? Viết tay tường minh và dễ truy vết; source generator giảm mã lặp nhưng thêm một công cụ. Cần chọn một cách cho toàn dự án.
- **Q3.** R6 (không truy cập bảng chéo) có kiểm bằng test được không? Đề xuất: test liệt kê các `IEntityTypeConfiguration` và `DbSet` của mỗi module, rồi kiểm mỗi bảng có đúng tiền tố và chỉ module chủ đăng ký. Truy cập qua SQL thô vẫn cần review.
- **Q4.** ADR-025 (2): interface của module B có bắt buộc gọi qua Handler (`ISender`), hay được phép gọi repository của B? Đề xuất: bắt buộc qua Handler, để quyền và quy tắc nghiệp vụ chỉ có một chỗ.
- **Q5.** Có chấp nhận ngoại lệ trong test kiến trúc không? Đề xuất: không; mỗi ngoại lệ là một ADR.
- **Q6.** Danh sách bảng dùng chung và module chủ (`shared_asset_ledger`, `shared_reminder_log`, `shared_outbox_message`, `shared_work_calendar`, `shared_audit_log`, `shared_file_object`, `shared_ai_suggestion`) đã đúng chưa? Đặc biệt `shared_reminder_log` và `shared_outbox_message` không thuộc riêng module nào.
- **Q7.** Có cần cổng CI nào khác (phân tích tĩnh, kiểm tra OpenAPI khớp contract) trước khi merge không?

## 6. Bước tiếp theo sau khi chốt

1. Tạo project `HRM.ArchitectureTests` (đã có trong `Tests/` theo ADR-018) và viết các test R1…R10 đã chốt.
2. Thêm ESLint boundaries cho `hrm-web`.
3. Thêm cổng CI.
4. Mỗi quy tắc mới được thêm vào bảng mục 2 và có test đi kèm.
