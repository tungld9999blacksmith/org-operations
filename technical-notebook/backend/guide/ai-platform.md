# Nền tảng AI: Microsoft.Extensions.AI, Semantic Kernel và RAG

Tài liệu này thay thế ba tài liệu AI của EV Care (quy ước agent, hướng dẫn dev agent, định tuyến LLM và quản lý prompt). Ở HRM, phần AI **mới có hạ tầng**; module `Assistant` còn trống. Đọc mục 1 trước để biết những gì đã có và những gì chưa.

> Trạng thái: hạ tầng đã có trong `Platform/HRM.Platform.AI`. Chưa có tool, agent, prompt hay eval nào chạy trong backend. Module `Modules/Assistant` mới có khung.

## 1. Đã có gì

| Thành phần | Vị trí | Trạng thái |
|---|---|---|
| `IChatClient` (M.E.AI) through an OpenAI-compatible endpoint | `AiHostingExtensions.AddHrmAi` | Registered; works only when `Ai:Enabled = true` |
| Pipeline `IChatClient`: che dữ liệu → cache phản hồi (Redis) → gọi tool → OpenTelemetry → log | `MaskingChatClient`, `UseDistributedCache`, `UseFunctionInvocation`, `UseOpenTelemetry`, `UseLogging` | Đã đăng ký |
| `IEmbeddingGenerator` | `AddEmbeddingGenerator` | Registered when AI is enabled |
| Semantic Kernel | `AddKernel()` | Đã đăng ký; chưa có plugin nào |
| Che dữ liệu (`IDataMasker`) | `Masking/RegexDataMasker.cs` | Luôn đăng ký, kể cả khi AI tắt |
| Vector store for RAG (`IKnowledgeIndex`) | `Knowledge/ChromaKnowledgeIndex.cs`, `QdrantKnowledgeIndex.cs` | Two adapters exist; no module calls them yet |
| MCP server | `MapMcp` khi `Ai:Mcp:Enabled = true` | Khung có sẵn; chưa có tool (`[McpServerToolType]`) |
| A2A (Agent Card, task endpoint) | — | Chưa triển khai (ADR-019, bước sau) |
| Module Assistant (gợi ý AI, agent) | `Modules/Assistant/` | Chỉ có README khung |

Nguyên tắc chung: [ADR-019](../../../onboarding/docs/architecture/arc42/09-architecture-decisions.md) (nền tảng AI), [ADR-007](../../../onboarding/docs/architecture/arc42/09-architecture-decisions.md) (AI Gateway).

## 2. Configuration

Section `Ai` trong `appsettings` (mặc định trong `appsettings.json`: `Enabled = false`):

| Khoá | Ý nghĩa | Ghi chú |
|---|---|---|
| `Ai:Enabled` | Enables `IChatClient` and embeddings | With `false`, every manual flow still works (NFR-AI-05) |
| `Ai:Endpoint` | Endpoint tương thích OpenAI, ví dụ `https://api.openai.com/v1` hoặc Ollama | |
| `Ai:ApiKey` | Model API key | **Do not** put it in `appsettings`; use user-secrets or environment variables |
| `Ai:ChatModel`, `Ai:EmbeddingModel` | Model names | No specific model is settled in the repo yet |
| `Ai:VectorStore:Provider` | `Chroma` (dev) or `Qdrant` (staging, production) | See [vector-store.md](vector-store.md) |
| `Ai:VectorStore:Dimensions` | Vector dimension | Must match the embedding model |
| `Ai:Mcp:Enabled`, `Ai:Mcp:Path` | Enables MCP and its path (default `/mcp`) | Enable only when authentication exists (ADR-016) |

Ghi đè bằng biến môi trường dùng dấu gạch dưới kép: `Ai__Enabled=true`, `Ai__VectorStore__Provider=Qdrant`.

## 3. Ràng buộc nghiệp vụ AI

Các quy tắc này lấy từ [onboarding/docs/api/README.md](../../../onboarding/docs/api/README.md) (mục AI policy) và [BR-COM-01…04](../../../onboarding/docs/requirements/business-rules.md). Mọi tính năng AI của HRM phải tuân thủ:

1. **Gợi ý, không tự thực hiện.** `requestAiSuggestion` chỉ tạo bản ghi `PENDING`, không đổi dữ liệu nghiệp vụ. Người dùng phải chấp nhận (`applyAiSuggestion`) để ghi dữ liệu, và ghi đó đi qua module sở hữu với quyền người gọi.
2. **Danh tính từ phiên, không từ model.** `user_id` và quyền lấy từ `ICurrentUser`, không từ tham số do LLM sinh. Model không được chọn người dùng khác hoặc hồ sơ khác.
3. **Tính toán tất định nằm ngoài model.** Hạn, trạng thái thời gian, số liệu ngày công do domain tính. LLM chỉ diễn giải.
4. **Đánh dấu nội dung AI.** Thư, ticket hay tài liệu có nội dung AI mang cờ `aiGenerated = true` (BR-ONB-19).
5. **Che dữ liệu trước khi gửi model.** Mọi input đi qua `IDataMasker` (NFR-AI-02). Xem [security-pii.md](security-pii.md).
6. **Không gửi bệnh lý cho AI.** Chỉ lưu kết luận đủ/không đủ (BR-DOC-09).
7. **Không có chat tự do** trong phạm vi hiện tại (BR-COM-04, còn mâu thuẫn với prototype: Q-27).

## 4. Che dữ liệu

`RegexDataMasker` là bộ che mặc định, theo ba mẫu:

| Mẫu | Thay bằng |
|---|---|
| Email `[\w.+-]+@[\w-]+\.[\w.-]+` | `[EMAIL]` |
| Dãy số từ 9 chữ số trở lên (CCCD, số tài khoản) | `[SỐ]` |
| Số điện thoại Việt Nam `(+84|0)…` | `[ĐIỆN_THOẠI]` |

Giới hạn đã biết: bộ từ điển tên người và chặn từ khoá sức khoẻ (Sprint 4 trong comment của lớp) **chưa có**. Không dùng regex làm lớp bảo vệ duy nhất cho dữ liệu nhạy cảm; xem [security-pii.md](security-pii.md).

## 5. Thêm một tool (khi module Assistant có nhu cầu)

Quy ước theo ADR-019 và [src/README.md](../../../src/README.md) mục 5 (MCP):

- Một tool là một file `<UseCase>Tool.cs` trong slice của module, dùng `[McpServerToolType]` và `[McpServerTool]`.
- Tool gọi lại **cùng command** qua `ISender` mà endpoint HTTP dùng. Quyền được kiểm trong handler, không trong tool.
- Lấy danh tính từ `ICurrentUser`, không nhận `userId` làm tham số của tool.
- Đăng ký assembly của module trong `builder.AddHrmAi(...)` (đã làm cho Onboarding).
- Bật `Ai:Mcp:Enabled` chỉ khi xác thực đã hoạt động.

Trạng thái: chưa có tool nào; khung đã sẵn sàng.

## 6. RAG

Luồng dự kiến: chunk tài liệu đã duyệt → embedding → `IKnowledgeIndex.UpsertAsync` → khi truy vấn, `SearchAsync` lấy `top` đoạn gần nhất → đưa vào prompt cùng nguồn. Chi tiết adapter ở [vector-store.md](vector-store.md).

Chỉ lưu tài liệu nội bộ đã duyệt, không lưu dữ liệu cá nhân (xem mô tả `IKnowledgeIndex` trong `Shared/HRM.Platform.Abstractions/AI/IKnowledgeIndex.cs`).

## 7. Telemetry AI

- Nguồn đo `ActivitySource`/`Meter` là `HRM.AI` (`AiTelemetry.SourceName`).
- `ServiceDefaults` thu thêm các nguồn `Experimental.Microsoft.Extensions.AI`, `Microsoft.SemanticKernel*`, `Experimental.ModelContextProtocol`.
- `EnableSensitiveData = false`: span không ghi nội dung prompt hay câu trả lời.
- Xem trace trên Grafana: [../../observability/observability-usage.md](../../observability/observability-usage.md).

## 8. Những thứ chưa có (đừng giả định là đã có)

- Quản lý prompt có phiên bản, eval và đo chi phí theo lượt: EV Care có, HRM chưa.
- Định tuyến model theo giai đoạn và fallback: chưa có. Hiện một `Ai:ChatModel` cho tất cả.
- Hàng đợi gợi ý AI và bảng `shared_ai_suggestion`: thiết kế ở [data model](../../../onboarding/docs/05-data-model.md), chưa tạo migration.
- Đánh giá chất lượng gợi ý (red-team, bias): chưa có.
