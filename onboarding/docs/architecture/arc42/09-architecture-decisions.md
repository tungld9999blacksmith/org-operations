# 9. Architecture Decisions

ADR dùng chung cho cụm HRM (Onboarding, Offboarding). Bộ Offboarding tham chiếu cùng số. ADR-009…012 được định nghĩa trong [offboarding arc42 mục 9](../../../../offboarding/docs/architecture/arc42/09-architecture-decisions.md) (cùng không gian số); ADR-023…030 là quyết định về ranh giới module, giao tiếp, outbox, job nền, transaction và domain. Stack chốt ngày 22/11/2026: ASP.NET Core API + React, một người phát triển (ADR-001, 002, 004, 013–017). Cấu trúc mã theo kiến trúc Strata, AI, quan sát, Redis, Teams: ADR-018–022.

## ADR-001 Frontend React SPA

| | |
|---|---|
| **Context** | Cần frontend cho app shell theo vai trò, cổng người mới, cổng người nghỉ. Prototype ver-2 đã chuyển sang React trong `hrm/src/hrm-web` (22/11/2026). Một người phát triển toàn bộ. |
| **Decision** | React 19 + TypeScript + Vite, SPA ở `hrm/src/hrm-web`. UI: Tailwind v4, shadcn (base-nova, `@base-ui/react`), `lucide-react`. Routing: React Router 7. Dữ liệu server: TanStack Query; kiểu request/response sinh từ `openapi.yaml`. Bản build tĩnh được HRM.Api phục vụ (ADR-015). |
| **Status** | Accepted — 22/11/2026 |
| **Consequences** | `HRM.Web` (Blazor) đã gỡ khỏi solution (ADR-018). Cấu trúc SPA: `app/ config/ styles/ layout/ shared/ modules/` khớp module backend. Quy tắc nghiệp vụ, quyền, hạn vẫn ở backend; SPA chỉ ẩn/hiện. Store mock hiện tại (`src/lib/store.ts`) được thay bằng query/mutation theo `operationId`. |
| **Alternatives** | Blazor: một ngôn ngữ C#, nhưng phải dựng lại toàn bộ prototype. Angular: hệ sinh thái lớn, không có lợi thế khi đã có bản React. |

## ADR-002 Backend ASP.NET Core, modular monolith

| | |
|---|---|
| **Context** | Stack đã chốt: ASP.NET Core API + React (22/11/2026). Onboarding, Offboarding, Ticket M3, Thanh tra M4 dùng chung người dùng, ticket, Sổ cấp phát, audit. |
| **Decision** | Một backend ASP.NET Core (.NET 10) trong `hrm/src/HRM.slnx`, mỗi module nghiệp vụ một class library trong `Modules/` (`Onboarding`, `Offboarding`, `TicketManagement`, `Assets`, `Organization`, `IdentityAccess`, `Notifications`, `Assistant`, `TeamsIntegration`, `ComplianceInspection`); phần dùng chung ở `Shared/` và `Platform/`; `Host/HRM.Api` là host duy nhất. Chung một database schema `hrm`. Tổ chức bên trong module: ADR-018. |
| **Status** | Accepted — 22/11/2026 |
| **Consequences** | Giao dịch xuyên module đơn giản (phát hành + ticket); cần kỷ luật ranh giới module. |
| **Alternatives** | Microservice từng module — phức tạp vận hành, giao dịch phân tán, chưa cần ở V1. |

## ADR-003 REST + OpenAPI contract-first, Problem Details

| | |
|---|---|
| **Context** | Frontend chưa chốt; cần hợp đồng ổn định. |
| **Decision** | REST/JSON, OpenAPI 3.0 là nguồn sự thật; lỗi RFC 7807; `operationId` ổn định; `x-roles` cho phân quyền. |
| **Status** | Accepted |
| **Consequences** | Sinh kiểu TypeScript cho React (`openapi-typescript`) từ `openapi.yaml`; lint OpenAPI trong CI; test hợp đồng so phản hồi với schema. |
| **Alternatives** | GraphQL — chưa cần. |

## ADR-004 PostgreSQL

| | |
|---|---|
| **Context** | Dữ liệu quan hệ chặt (process → chặng → kết quả → người); cần transaction, ràng buộc duy nhất. Hạ tầng dự án đã dựng PostgreSQL 18.7 trong `HRM.AppHost` và `docker-compose.yml`. |
| **Decision** | PostgreSQL 18.7, database `hrm`, schema `hrm`. Truy cập qua EF Core (ADR-013). |
| **Status** | Accepted — 22/11/2026 |
| **Consequences** | Dùng kiểu `timestamptz` cho mọi thời điểm (UTC), `date` cho D0/LWD, `jsonb` cho payload audit và gợi ý AI; enum lưu dạng `text` có `CHECK`. Index một phần `WHERE completed_at IS NULL` cho truy vấn quá hạn. |
| **Alternatives** | SQL Server — hợp hệ .NET nhưng khác hạ tầng đã dựng, tốn license. |

## ADR-005 Ticket thực hiện dùng nền tảng ticket M3

| | |
|---|---|
| **Context** | Ticket phê duyệt và ticket thực hiện cùng cơ chế nhận, chuyển, hạn, thông báo, Teams. |
| **Decision** | Onboarding/Offboarding tạo ticket thực hiện trên M3; module chỉ giữ liên kết chặng ↔ ticket và kết quả cần đạt. |
| **Status** | Accepted |
| **Consequences** | Phụ thuộc lịch phát triển M3; cần loại ticket "thực hiện" (chưa có trong prototype M3). |
| **Alternatives** | Ticket riêng cho onboarding — trùng chức năng. |

## ADR-006 Hạn và trạng thái thời gian tính ở backend

| | |
|---|---|
| **Context** | Yêu cầu 18/11: hệ thống tự kiểm tra theo thời gian, hiển thị quá hạn ở từng bước. AI-2: số do code tính. |
| **Decision** | Lưu `dueAt` (UTC) cho chặng, kết quả, việc chuẩn bị, ticket; tính `timeStatus` khi đọc; Worker quét để nhắc; ngưỡng và lịch làm việc cấu hình. |
| **Status** | Accepted (ngưỡng OPEN) |
| **Consequences** | Không có cột trạng thái bị lệch; truy vấn "quá hạn" dựa trên `dueAt` có index. |
| **Alternatives** | Lưu cột trạng thái cập nhật bằng job — dễ lệch khi job trễ. |

## ADR-007 AI Gateway

| | |
|---|---|
| **Context** | AI-1…AI-5, NFR-AI-01, 02, 05, 06. |
| **Decision** | Mọi gọi OCR/AI qua một component: che dữ liệu, log, lưu gợi ý chờ Áp dụng, timeout có fallback. Hiện thực: `Platform/HRM.Platform.AI` (pipeline `IChatClient`) + module `Assistant` — chi tiết ADR-019. |
| **Status** | Accepted |
| **Consequences** | Đổi nhà cung cấp AI không ảnh hưởng module; nơi xử lý dữ liệu chờ Q-15. |
| **Alternatives** | Gọi trực tiếp từ từng module — khó kiểm soát. |

## ADR-008 Lưu tệp trên object storage mã hoá

| | |
|---|---|
| **Context** | Ảnh giấy tờ, tài liệu lớn; NFR-SEC-01, 03. |
| **Decision** | Object storage mã hoá; database chỉ giữ metadata (`shared_file_object`); tải qua URL ký ngắn hạn do backend cấp. Truy cập qua `IFileStorage` với một S3 API duy nhất: local (dev) dùng **MinIO**; production dùng **AWS S3**. |
| **Status** | Accepted — 23/11/2026 (MinIO local, AWS S3 production). Vùng AWS chờ Q-15. |
| **Consequences** | Cùng mã chạy trên MinIO và AWS S3, chỉ khác endpoint và credential theo môi trường. Vùng AWS S3 và yêu cầu lưu dữ liệu trong nước cần Pháp chế xác nhận (Q-15). |
| **Alternatives** | Lưu BLOB trong database — nặng backup. |

## ADR-013 EF Core 10 + Npgsql, một DbContext

| | |
|---|---|
| **Context** | Một người phát triển; cần migration có phiên bản, LINQ an toàn tham số, ít mã lặp. `HRM.Api` đã tham chiếu `Aspire.Npgsql`. |
| **Decision** | EF Core 10 với provider Npgsql. Một `HrmDbContext` ở `Platform/HRM.Platform.Persistence`; mỗi module đăng ký cấu hình entity của mình (`IEntityTypeConfiguration`) bằng quét assembly. Migration nằm ở `Platform/HRM.Platform.Persistence/Migrations`, chạy bằng job riêng trước khi app khởi động. Tên bảng, cột `snake_case` (`UseSnakeCaseNamingConvention`). Khoá chính `bigint` identity (khớp `int64` của API). Đồng thời lạc quan bằng cột `version` (`[ConcurrencyCheck]`, tăng ở `SaveChanges`). |
| **Status** | Accepted — 22/11/2026 |
| **Consequences** | Module không truy cập `DbSet` của module khác; đọc chéo qua interface ứng dụng. Truy vấn đọc dùng `AsNoTracking` và projection thẳng sang DTO. |
| **Alternatives** | Dapper — nhanh nhưng phải tự viết mapping, migration. Mỗi module một DbContext — tách sạch hơn nhưng giao dịch phát hành + ticket phải phối hợp hai context. |

## ADR-014 Mẫu ứng dụng: MediatR + FluentValidation theo operationId

| | |
|---|---|
| **Context** | API có 61 operation (Onboarding) và 53 (Offboarding). Solution đã tham chiếu MediatR 15 và FluentValidation 12. |
| **Decision** | Mỗi `operationId` là một request MediatR (`Command` ghi, `Query` đọc) với một handler. Pipeline chung theo thứ tự: Logging → Authorization (vai trò + phạm vi, ADR-016) → Validation (FluentValidation) → Transaction + Outbox (chỉ cho Command). Endpoint Minimal API của slice (ADR-018) chỉ map HTTP ↔ request và trả `ProblemDetails`. Pipeline đặt ở `HRM.Platform.Infrastructure`. |
| **Status** | Accepted — 22/11/2026 |
| **Consequences** | Tên lớp khớp hợp đồng (`PublishProcessCommand` ↔ `publishProcess`), dễ truy vết. Quy tắc nghiệp vụ nằm trong entity và policy, không nằm trong endpoint. MediatR 13+ dùng giấy phép thương mại (miễn phí cho doanh nghiệp nhỏ) — kiểm điều kiện, hoặc thay bằng dispatcher tự viết cùng giao diện. |
| **Alternatives** | Service lớn theo module — ít file hơn nhưng handler dài, khó test riêng. |

## ADR-015 Một gói triển khai cho một người vận hành

| | |
|---|---|
| **Context** | Một người phát triển và vận hành. NFR-AVAIL-01 chỉ yêu cầu 99,5% trong giờ làm việc. `HRM.AppHost` (Aspire) đã có Postgres, Redis. |
| **Decision** | Một container `hrm-api` chứa: REST API, bản build tĩnh của SPA (phục vụ ở `/`, fallback về `index.html`), và các job nền chạy dạng `BackgroundService` (nhắc, leo thang, OCR nền, outbox email, cảnh báo sau LWD). Redis 8.10.3 dùng cho cache và khoá phân tán của job (ADR-021). Môi trường dev chạy bằng Aspire (`HRM.AppHost`: Postgres, Redis, API, Vite dev server có proxy `/api`). Production: Docker Compose trên một máy chủ Linux sau reverse proxy TLS. |
| **Status** | Accepted — 22/11/2026 (nơi đặt máy chủ: OPEN) |
| **Consequences** | Cùng origin nên không cần CORS. Job chạy trong cùng tiến trình: trạng thái nhắc lưu ở `shared_reminder_log` để không mất khi khởi động lại (NFR-AVAIL-02); khoá Redis chống chạy trùng khi sau này có nhiều instance. Khi tải tăng, tách job thành container `hrm-worker` dùng cùng mã (thêm một host mỏng) mà không đổi kiến trúc. |
| **Alternatives** | Tách sẵn Web, API, Worker thành ba container — đúng sách hơn nhưng tăng việc vận hành cho một người. |

## ADR-016 Xác thực OIDC, phân quyền trong HRM

| | |
|---|---|
| **Context** | API khai báo `bearerAuth` (JWT). Nhân viên đăng nhập SSO công ty; người mới chưa có tài khoản công ty cần tài khoản tạm (NFR-SEC-04); người nghỉ có thể cần vào cổng sau LWD (NFR-SEC-06). |
| **Decision** | SPA đăng nhập bằng OIDC Authorization Code + PKCE với IdP công ty và gửi `Authorization: Bearer` cho API. Người mới, người nghỉ sau LWD dùng tài khoản tạm do HRM cấp (đăng nhập bằng mã một lần qua email cá nhân), token cùng định dạng, phạm vi `Own`. Vai trò và phạm vi (Own / Team / Dept / All) đọc từ bảng phân quyền của HRM theo `sub`, không lấy từ nhóm của IdP. |
| **Status** | Proposed — IdP cụ thể OPEN (đề xuất Microsoft Entra ID vì công ty dùng Teams/Outlook) |
| **Consequences** | Phân quyền kiểm ở pipeline Authorization (ADR-014) cho mọi operation theo `x-roles`, `x-scope` trong `openapi.yaml`. Dev dùng IdP giả lập (token ký bằng khoá dev) để làm việc không cần mạng công ty. |
| **Alternatives** | Cookie BFF — an toàn hơn cho token trên trình duyệt nhưng thêm lớp proxy; có thể chuyển sau vì SPA và API cùng origin. |

## ADR-017 Chiến lược kiểm thử cho một người

| | |
|---|---|
| **Context** | Không có tester riêng; cần tự tin khi sửa engine dùng chung (ADR-009). |
| **Decision** | Backend: xUnit; unit test cho entity, policy, tính hạn, `timeStatus`; integration test qua `WebApplicationFactory` + Testcontainers PostgreSQL cho mỗi operation P1 (thành công, 400, 403, 404, 409/422); architecture test (NetArchTest) cưỡng chế hướng phụ thuộc. Frontend: Vitest + Testing Library cho hook và component có logic; Playwright cho 3 luồng khói (soạn và phát hành process, back-office nhận ticket, cổng người nghỉ). CI chạy `dotnet test`, `npm run build`, `npm run lint` mỗi lần push. |
| **Status** | Accepted — 22/11/2026 |
| **Consequences** | Mã kiểm thử nằm ở `Tests/*` (chia thư mục theo module) và `hrm-web/src/**/*.test.tsx`. Mã test trong traceability ghi `PLANNED` tới khi có bằng chứng chạy. |
| **Alternatives** | Chỉ test thủ công — rủi ro hồi quy cao khi một người sửa engine dùng chung. |

## ADR-018 Tổ chức mã: modular monolith + clean architecture + vertical slice (theo Strata ADR-04)

| | |
|---|---|
| **Context** | Khung solution cũ chia lớp ngang (`HRM.Domain`, `HRM.Application`, `HRM.Infrastructure`) cộng project module rỗng và Blazor `HRM.Web`. Dự án Strata đã chốt cách tổ chức lai (ADR-04) phù hợp một người làm: ranh giới module rõ, dễ đổi từng use case. |
| **Decision** | `hrm/src/`: `Host/` (HRM.Api là executable duy nhất, HRM.AppHost chỉ cho dev, HRM.ServiceDefaults), `Shared/` (SharedKernel, ProcessKernel, Platform.Abstractions), `Platform/` (Persistence, Infrastructure, AI), `Modules/` (mỗi module một class library, năm thư mục `Domain`, `Interfaces`, `Common`, `Infrastructure`, `Features`), `Tests/` (Unit, Integration, Architecture). Mỗi `operationId` là một slice `Features/<OperationId>/` (Command/Query, Validator, Handler, Response, Endpoint Minimal API; tuỳ chọn Tool MCP). Chỉ `Interfaces` là public. Frontend React đối xứng: `modules/<module>/features/<feature>/presentation`, `shared/`, `layout/`, `config/`, `app/`. Chi tiết: [src/README](../../../../src/README.md), [hrm-web/README](../../../../src/hrm-web/README.md). |
| **Status** | Accepted — 22/11/2026. Thay phần "Controller" của ADR-014. |
| **Consequences** | Khác Strata ở hai điểm: giữ một `HrmDbContext` (ADR-013) nên `Infrastructure` của module được tham chiếu `HRM.Platform.Persistence`; thêm `HRM.ProcessKernel` làm shared kernel cho engine process (ADR-009). Ranh giới thư mục không do compiler chặn → `HRM.ArchitectureTests` và ESLint `no-restricted-imports` là bắt buộc trong CI. Mã cũ (Blazor, lớp ngang) chuyển vào `_to_delete/src-legacy-2026-11-22`. |
| **Alternatives** | Giữ lớp ngang — handler, service lớn dần theo module; nhiều project mỗi module — thêm việc bảo trì không thêm cách ly. |

## ADR-019 Nền tảng AI: Microsoft.Extensions.AI, Semantic Kernel, ChromaDB/Qdrant, MCP, A2A

| | |
|---|---|
| **Context** | Agent checklist (AGT-ONB-001), trợ lý tạo ticket trên Teams (ADR-022), RAG trên chính sách/quy trình. Ràng buộc NFR-AI-01, 02, 05, 06; nhà cung cấp model chưa chốt (Q-15, AGT-ONB-001-Q1). |
| **Decision** | (1) **Microsoft.Extensions.AI** là lớp trừu tượng: `IChatClient`, `IEmbeddingGenerator` với middleware theo thứ tự che dữ liệu → cache Redis → gọi công cụ → OpenTelemetry (GenAI) → log; nhà cung cấp qua API tương thích OpenAI (OpenAI, Azure OpenAI, Ollama…) chọn bằng cấu hình `Ai:*`. (2) **Semantic Kernel** điều phối prompt, plugin, agent trên `IChatClient` đó, chỉ dùng trong `Modules/Assistant/Infrastructure`. (3) **Vector store** sau port `IKnowledgeIndex`: **ChromaDB** cho dev (AppHost), **Qdrant** cho staging và production (`Ai:VectorStore:Provider`). Chỉ lưu tài liệu nội bộ đã duyệt, không lưu dữ liệu cá nhân. (4) **MCP server** `/mcp` (ModelContextProtocol.AspNetCore): mỗi slice có thể thêm `<UseCase>Tool.cs` gửi cùng command qua `ISender` — quyền kiểm trong handler như HTTP. Bật khi đã có xác thực (`Ai:Mcp:Enabled`). (5) **A2A**: công bố agent HRM (Agent Card) và gọi agent bên ngoài bằng A2A.AspNetCore (đang preview). Gói đặt ở `Platform/HRM.Platform.AI`. |
| **Status** | Accepted — 22/11/2026 (nhà cung cấp model, nơi xử lý dữ liệu: OPEN) |
| **Consequences** | Đổi model hay vector DB chỉ đổi cấu hình/adapter. AI tắt (`Ai:Enabled=false`) thì không đăng ký `IChatClient`; mọi luồng làm tay được (NFR-AI-05). Semantic Kernel có hướng kế nhiệm là Microsoft Agent Framework; giữ SK sau port để đổi được. A2A SDK còn preview — chỉ bật khi có đối tác agent cụ thể. |
| **Alternatives** | Gọi SDK nhà cung cấp trực tiếp — khó đổi, không có middleware chung. pgvector thay Chroma/Qdrant — ít thành phần hơn, có thể thêm adapter sau. |

## ADR-020 Quan sát: OpenTelemetry cho mọi tín hiệu; Aspire dashboard + LGTM + Langfuse

| | |
|---|---|
| **Context** | Một người vận hành cần tìm lỗi nhanh khi dev và có lịch sử khi chạy thật; agent AI cần theo dõi prompt, token, chi phí. |
| **Decision** | Mọi log, metric, trace đi qua **OpenTelemetry (OTLP)** từ `HRM.ServiceDefaults` (nguồn `HRM.*`, M.E.AI, Semantic Kernel, MCP). Đích: (1) **Aspire dashboard** — AppHost khi dev, container khi chạy docker; (2) **OTel Collector** → **Tempo** (trace), **Loki** (log, OTLP native), **Prometheus** (metric, OTLP receiver; Tempo metrics-generator remote write) → **Grafana**, chạy bằng Docker (`hrm/src/observability`); (3) **Langfuse** (tự host, profile `langfuse`) nhận riêng span GenAI do collector lọc, để quan sát AI agent. Metric hạ tầng (PostgreSQL, Redis, Qdrant) thu bằng receiver của collector. Khi dev bằng AppHost, đặt `Observability:CollectorEndpoint` để xuất song song tới dashboard và collector. |
| **Status** | Accepted — 22/11/2026 |
| **Consequences** | Không sink log riêng; log mang `trace_id` để Grafana nối trace ↔ log, exemplar nối metric → trace. Span AI không chứa nội dung prompt (`EnableSensitiveData=false`); bật nội dung chỉ trong Langfuse dev nếu cần, sau khi đã che. Stack LGTM + Langfuse tốn tài nguyên (Langfuse cần ClickHouse, MinIO) — tắt Langfuse khi không làm AI. |
| **Alternatives** | Chỉ Aspire dashboard — không lưu lâu, không cảnh báo. Elastic/Seq — thêm định dạng riêng, không thống nhất OTLP. |

## ADR-021 Redis

| | |
|---|---|
| **Context** | Redis 8.10.3 đã có trong AppHost và docker-compose. |
| **Decision** | Đăng ký qua Aspire `AddRedisDistributedCache("redis")` (IConnectionMultiplexer + IDistributedCache). Dùng cho: khoá phân tán job nền (`IDistributedLock`, ADR-015); cache phản hồi model và embedding (M.E.AI `UseDistributedCache`); cache đọc ngắn hạn (lịch làm việc, cấu hình mẫu); về sau backplane SignalR khi nhiều instance. Không lưu dữ liệu nghiệp vụ duy nhất trong Redis — mất Redis chỉ chậm hơn, không mất dữ liệu. |
| **Status** | Accepted — 22/11/2026 |
| **Consequences** | Khoá có thời hạn; job phải chịu được chạy lại. Metric Redis thu qua collector (ADR-020). |
| **Alternatives** | Khoá bằng PostgreSQL advisory lock — đủ cho một instance, nhưng Redis đã sẵn và còn dùng cho cache. |

## ADR-022 Kênh Microsoft Teams cho ticket: Chat Bot, Tab, Adaptive Card, Message Extension

| | |
|---|---|
| **Context** | Người dùng tạo và xử lý ticket (module ticket — khác Onboarding, Offboarding) ngay trong Teams. |
| **Decision** | Module `Modules/TeamsIntegration` là adapter kênh, dùng **Microsoft 365 Agents SDK** trong cùng tiến trình `hrm-api`, endpoint `/api/messages` đăng ký qua Azure Bot Service. Bao gồm: **Chat Bot** (hội thoại → agent `Assistant` trích trường → Adaptive Card điền sẵn → người dùng xác nhận, HITL); **Adaptive Card** Universal Actions (`Action.Execute`) để tạo, chấp nhận, từ chối ticket trên card và cập nhật card cho mọi người; **Message Extension** (tìm ticket, tạo ticket từ tin nhắn, unfurl link HRM); **Tab** cá nhân là trang React trong `hrm-web` (`/teams/tickets`) dùng Teams SSO. Mọi hành động gọi `TicketManagement` qua `Interfaces`; gói ứng dụng ở `hrm/src/teams-app`. |
| **Status** | Accepted — 22/11/2026 (app registration, tenant: chờ IdP ADR-016) |
| **Consequences** | Quy tắc ticket chỉ ở TicketManagement, Teams không có đường tắt. Tin nhắn chủ động cần lưu ConversationReference. Dev cần Dev Tunnels. Telemetry bot đi qua OpenTelemetry như phần còn lại. |
| **Alternatives** | Teams SDK (Teams AI library v2) — gọn cho Teams nhưng chỉ một kênh; Power Automate — không kiểm soát quyền và dữ liệu như backend. |

## ADR-023 Ranh giới module và quyền sở hữu entity

| | |
|---|---|
| **Context** | Onboarding, Offboarding và TicketManagement dùng chung người nhận việc, phòng ban, ticket và Sổ cấp phát. Khi một module đọc hoặc ghi bảng của module khác, ràng buộc ẩn tăng lên và sửa một module làm vỡ module khác. |
| **Decision** | (1) Mỗi module (`Modules/<X>`) **sở hữu** entity, aggregate, repository và bảng của mình, tên bảng có tiền tố module (`onb_`, `ofb_`, `tkt_`). Chỉ module sở hữu được ghi vào bảng đó. (2) Module khác cần dữ liệu thì inject **interface public** trong `Modules/<X>/Interfaces/`; module sở hữu cài đặt interface này. Interface trả DTO hoặc contract, không trả entity hay aggregate. (3) Entity **dùng chung** (người nhận việc, phòng ban, Sổ cấp phát `shared_asset_ledger`) đặt trong `Shared/HRM.SharedKernel`, gồm model, entity và interface repository. Cài đặt EF nằm trong `HRM.Platform.Persistence`. Mỗi bảng dùng chung có **một module chủ** ghi trong bảng quyền sở hữu của `05-data-model`; module khác chỉ đọc. (4) Repository của aggregate nội bộ nằm trong `Domain/Repositories`, kiểu `internal`, không public. |
| **Status** | Accepted — theo quyết định của chủ dự án, 23/11/2026. |
| **Consequences** | Ranh giới module được giữ bằng quy tắc (interface public, repository internal). Compiler chỉ chặn truy cập giữa assembly; truy cập bảng chéo cần `HRM.ArchitectureTests` (xem `discussions/architecture-enforcement.md`). Vai trò "chủ" của bảng dùng chung phải ghi rõ trong `05-data-model`. |
| **Alternatives** | Entity dùng chung chỉ truy cập qua API của module chủ, không có SharedKernel: ranh giới chặt hơn nhưng mọi nơi đọc đều phụ thuộc module chủ và tăng số lượt gọi. Phù hợp hơn nếu tách service sau này. |

## ADR-024 Hạ tầng dùng chung, trừu tượng hoá bằng interface

| | |
|---|---|
| **Context** | Redis, object storage (MinIO local, AWS S3 production — ADR-008), email, OpenTelemetry và đồng hồ hệ thống được dùng bởi nhiều module. Nếu module gọi SDK trực tiếp thì đổi nhà cung cấp phải sửa nhiều nơi. |
| **Decision** | Hạ tầng kỹ thuật là dùng chung toàn dự án, nằm ở `HRM.Platform.*` (adapter cài đặt) và `HRM.Platform.Abstractions` (interface). Tầng ứng dụng của module (`Domain`, `Common`, `Features`) chỉ phụ thuộc interface: `IClock`, `IFileStorage`, `IEmailSender`, `IDistributedLock`, `IOutbox`, `IUnitOfWork`, `ICurrentUser`. Chỉ `HRM.Platform.*` được tham chiếu SDK (AWS SDK, StackExchange.Redis, Microsoft Graph). Implementation được chọn theo cấu hình theo môi trường. |
| **Status** | Accepted — theo yêu cầu chủ dự án, 23/11/2026. |
| **Consequences** | Chuyển MinIO sang AWS S3 không đổi code module. Mọi thành phần kỹ thuật mới phải có interface trước khi dùng. Kiểm tra "không tham chiếu SDK ngoài Platform" đưa vào `HRM.ArchitectureTests`. |
| **Alternatives** | Gọi SDK trực tiếp trong module để giảm lớp trung gian: nhanh hơn lúc đầu nhưng khó thay thế và khó test. |

## ADR-025 Giao tiếp giữa các module: gọi đồng bộ qua interface (V1)

| | |
|---|---|
| **Context** | Cần một cách giao tiếp đơn giản nhất cho V1 (một người phát triển, một tiến trình). Giao tiếp bất đồng bộ cần cho thông báo và tệp, nhưng không cần cho mọi lời gọi. |
| **Decision** | (1) Module A cần chức năng của module B thì **inject interface public** của B (B đăng ký DI) và gọi trực tiếp. (2) Cài đặt của interface gọi **Handler** của B qua `ISender` (MediatR), để quy tắc nghiệp vụ và kiểm quyền chỉ có một nơi. (3) A không gọi repository, entity hay bảng của B. (4) Hiệu ứng phụ bất đồng bộ (email, thông báo, tệp) đi qua outbox (ADR-026), không gọi đồng bộ. (5) Lời gọi xuyên module chạy trong cùng transaction (ADR-029). |
| **Status** | Accepted — theo yêu cầu chủ dự án, 23/11/2026. Điểm (2) là giả định cần xác nhận: xem mục "Cần xác nhận" trong `discussions/architecture-enforcement.md`. |
| **Consequences** | Đơn giản, dễ debug, một transaction. Ràng buộc gọi lẫn nhau (A → B) vẫn còn; cần giữ đồ thị phụ thuộc không có chu trình. Khi tách tiến trình sau này, các interface này là điểm chuyển sang HTTP hoặc message. |
| **Alternatives** | Domain event trong tiến trình (MediatR notification) cho mọi tương tác: tách rời hơn, nhưng luồng nghiệp vụ bị phân mảnh và khó theo dõi. Message broker: thêm thành phần vận hành, chưa cần ở V1. |

## ADR-026 Transactional outbox

| | |
|---|---|
| **Context** | Phát hành process ghi dữ liệu và tạo ticket; phải gửi email, thông báo và tệp. Nếu gửi trực tiếp sau commit, tiến trình chết giữa chừng làm mất việc phụ, hoặc gửi việc chưa được commit. |
| **Decision** | (1) Bảng `shared_outbox_message` (tên thống nhất; các spec trước dùng `outbox_message` và `shared_outbox`) ghi **trong cùng transaction** với dữ liệu nghiệp vụ, gồm: `id`, `event_type`, `schema_version`, `aggregate_type`, `aggregate_id`, `payload` (jsonb, chỉ chứa id và dữ liệu tối thiểu), `dedup_key` (unique, nullable), `status` (`PENDING`, `SUCCEEDED`, `DEAD`), `attempts`, `next_attempt_at`, `lease_until`, `last_error_type` (chỉ tên lớp lỗi), `created_at`, `processed_at`, `trace_id`. (2) Interface `IOutbox.Publish(...)` chỉ thêm dòng, không commit. (3) `OutboxDispatcher` là `BackgroundService` (ADR-027): claim bằng `SELECT … FOR UPDATE SKIP LOCKED` kèm `lease_until`; gọi handler theo `event_type`; thành công → `SUCCEEDED`; lỗi → `PENDING` với backoff `base × 2^(n-1)`, jitter, tối đa `max`; vượt số lần → `DEAD`. (4) Mỗi `event_type` có đúng một handler, và **handler phải idempotent** (at-least-once). (5) Dọn dẹp: xoá `SUCCEEDED` cũ hơn 7 ngày; `DEAD` giữ để điều tra, có thao tác requeue. (6) Dispatcher được đánh thức sau commit bằng tín hiệu trong tiến trình và vẫn quét định kỳ làm lưới an toàn. |
| **Status** | Accepted — theo yêu cầu chủ dự án, 23/11/2026. Tham khảo thiết kế dự án P-146 (`backend/guide/outbox.md`), chuyển sang .NET. |
| **Consequences** | Đảm bảo không mất việc phụ; đổi lại là at-least-once và độ trễ vài giây. Mọi handler phải có khoá chống trùng (`event_id` hoặc `dedup_key`). Thêm một bảng và một worker phải theo dõi. Các event `DEAD` cần quy trình xử lý của vận hành. |
| **Alternatives** | Gọi trực tiếp sau commit: đơn giản nhưng mất việc khi lỗi. Redis Streams hoặc pub/sub làm nguồn: không bảo đảm ghi cùng transaction với dữ liệu (xem ADR-030). Hangfire enqueue cùng transaction: khả thi nhưng thêm lược đồ riêng. |

## ADR-027 Background job

| | |
|---|---|
| **Context** | Có nhiều việc định kỳ và việc nền: nhắc và leo thang, cảnh báo sau LWD, cảnh báo thanh toán, dispatcher outbox, dọn dữ liệu, xử lý OCR. ADR-015 đã chốt một tiến trình `hrm-api`, không có worker riêng. |
| **Decision** | (1) Mỗi job là `BackgroundService` đăng ký trong `hrm-api`. Job nằm trong `Modules/<X>/Jobs/` và có một lớp `IJob` (tên, lịch, hàm `RunAsync`). (2) **Thân job chỉ gửi một command qua `ISender`** tới handler của module sở hữu; job không chứa nghiệp vụ. (3) Mỗi lần chạy chỉ có một bản: khoá phân tán `IDistributedLock` (Redis, ADR-021) với TTL lớn hơn thời gian chạy tối đa, tự gia hạn. (4) Job **idempotent**: khoá nghiệp vụ (ví dụ `shared_reminder_log` với `(item, mốc)`) chặn việc làm lại. (5) Lỗi retry với backoff; ghi log có `traceId`, không ghi dữ liệu cá nhân. (6) Danh mục job và lịch: arc42 mục 8.15. |
| **Status** | Accepted — theo yêu cầu chủ dự án, 23/11/2026. |
| **Consequences** | Không cần thêm thành phần vận hành. Job phụ thuộc Redis cho khoá; khi Redis lỗi thì job không chạy và phải cảnh báo, không chạy song song. Cần kiểm thử job với đồng hồ giả (`IClock`) và kiểm thử restart giữa chừng. |
| **Alternatives** | Hangfire: có dashboard và retry, nhưng thêm lược đồ và vận hành. Quartz.NET: lịch mạnh, cấu hình nặng. Celery (P-146): chỉ dùng cho Python. Chọn BackgroundService cho V1 và xem lại nếu cần dashboard hoặc lịch phức tạp. |

## ADR-028 Domain thuần, cấu hình EF Core bằng Fluent API, Mapper trong Common

| | |
|---|---|
| **Context** | Nếu Domain phụ thuộc EF Core (data annotations, kiểu của EF) thì quy tắc nghiệp vụ phụ thuộc hạ tầng và khó test. Cần cách chuyển đổi rõ ràng giữa request, domain và response. |
| **Decision** | (1) `Domain` không tham chiếu EF Core, ASP.NET, MediatR, Redis hay SDK; không dùng data annotations. (2) Aggregate giữ invariant bằng method và setter `private`. (3) Ánh xạ bảng bằng `IEntityTypeConfiguration<T>` (Fluent API) trong `Modules/<X>/Infrastructure/Persistence/Configurations/`. (4) **Mapper** nằm trong `Modules/<X>/Common/Mappers/`, chuyển đổi hai chiều: Request → Command, Domain → Response. Mapper là code của module, viết tường minh (không dùng mapper dựa trên reflection). (5) Luồng: Endpoint nhận Request → Mapper → Command → Handler → Domain → Repository → Mapper → Response. |
| **Status** | Accepted — theo yêu cầu chủ dự án, 23/11/2026. Lựa chọn công cụ sinh mã cho Mapper (viết tay hay source generator) để mở ở `discussions/architecture-enforcement.md`. |
| **Consequences** | Domain test được không cần database. Phải viết Mapper cho mỗi response; đổi lại có code rõ ràng, dễ truy vết. |
| **Alternatives** | Entity EF làm domain (anemic): nhanh nhưng vi phạm DDD và phụ thuộc EF. AutoMapper: reflection, lỗi khó truy vết. |

## ADR-029 Ranh giới transaction

| | |
|---|---|
| **Context** | Một nghiệp vụ có thể thay đổi nhiều aggregate, có khi nhiều module (phát hành process tạo hồ sơ và ticket M3; hoàn thành ticket cấp phát ghi Sổ cấp phát và cập nhật chặng). Cần quy tắc rõ về nơi mở và nơi commit transaction. |
| **Decision** | (A) **Một use case = một transaction**, mở bởi pipeline (`TransactionBehavior`), mức Read Committed, `SaveChangesAsync` một lần cho mỗi use case. (B) Aggregate thuộc module nào thì **module đó là nơi duy nhất** được sửa aggregate; mọi thay đổi đi qua handler của module. (C) Nghiệp vụ xuyên module: handler của module khởi tạo nghiệp vụ gọi interface của module khác **trong cùng transaction** (cùng `IUnitOfWork` và `HrmDbContext`); module được gọi không tự commit. (D) Hiệu ứng ngoài database (email, S3, Teams, file Payroll) không nằm trong transaction; đi qua outbox ghi cùng transaction (ADR-026). (E) Đồng thời: `version` (lạc quan) làm mặc định; khoá bi quan `SELECT … FOR UPDATE` cho thao tác chống chạy đồng thời (phát hành, đặt lịch). |
| **Status** | Accepted — theo yêu cầu chủ dự án, 23/11/2026. |
| **Consequences** | Nghiệp vụ xuyên module là atomic. Mọi module phải đi qua handler để tham gia transaction. Nếu sau này tách database thì quy tắc (C) phải chuyển sang saga với outbox; khi đó ADR-002 cần xem lại. |
| **Alternatives** | Mỗi module một transaction và bù trừ khi lỗi: linh hoạt nhưng phức tạp và không cần ở V1 trên một database. Transaction phân tán (2PC): không phù hợp với hạ tầng hiện tại. |

## ADR-030 Redis và pub/sub: vai trò và giới hạn

| | |
|---|---|
| **Context** | Cần đẩy thông báo realtime tới client đang mở và tới Teams (ADR-022). P-146 dùng Redis pub/sub cho realtime và Redis Streams cho hàng đợi, và xác định Postgres là nguồn chuẩn. |
| **Decision** | (1) Redis dùng cho: cache (có TTL, không là nguồn chuẩn), khoá phân tán (job, phát hành), rate limit và **pub/sub**. (2) Pub/sub chỉ dùng để **đẩy realtime** sau khi dispatcher outbox đã xử lý và commit event. Pub/sub không đảm bảo giao nhận, nên không dùng cho việc phải chắc chắn xảy ra. (3) Client offline đồng bộ lại qua REST khi mở lại. (4) Redis lỗi thì cache quay về DB, khoá không cấp được thì thao tác bị từ chối an toàn (không chạy song song), và realtime tạm mất; dữ liệu không mất. |
| **Status** | Proposed — cân nhắc theo yêu cầu chủ dự án; cần xác nhận. |
| **Consequences** | Thông báo realtime có thể tới trễ hoặc không tới khi Redis lỗi; giao diện phải tải lại dữ liệu khi có sự kiện. Không cần thêm message broker ở V1. |
| **Alternatives** | Redis Streams làm kênh chính: đảm bảo hơn, nhưng thêm consumer và xử lý lại. Message broker (RabbitMQ, Kafka): không cần ở V1. SignalR: có thể dùng làm kênh tới client, quyết định sau. |


## Decisions deferred

| Topic | Why deferred | Needed before |
|---|---|---|
| IdP cho SSO | ADR-016 | Sprint 1 (Foundation) |
| Nhà cung cấp model AI, nơi xử lý dữ liệu | ADR-019, Q-15 | Sprint 4 (agent) |
| App registration Teams, Azure Bot | ADR-022 | Sprint Teams |
| Nơi chạy Langfuse, Grafana khi production | ADR-020 | Trước go-live |
| Vùng AWS S3 production (region) | Q-15, Pháp chế | Trước Sprint 7 (giấy tờ) |
| Hosting, vùng lưu dữ liệu | Q-15, chính sách công ty | Bước 7 triển khai |
| Nguồn lịch rảnh | Q-28 | US-ONB-21 phần (b) |
| Chat trợ lý | Q-27 | Phát hành P2 |
