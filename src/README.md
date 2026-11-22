# HRM — mã nguồn

Backend ASP.NET Core (.NET 10) và frontend React (Vite) của HRM. Kiến trúc theo [ADR-018](../onboarding/docs/architecture/arc42/09-architecture-decisions.md#adr-018), cùng cách tổ chức với Strata (ADR-04): **modular monolith + clean architecture trong module + vertical slice cho use case + shared kernel**.

| Cấp | Kiểu | Ở đâu |
|---|---|---|
| Hệ thống | Modular monolith | Mỗi module nghiệp vụ một class library trong `Modules/`; một tiến trình `HRM.Api` |
| Module | Clean architecture | Năm thư mục `Domain`, `Interfaces`, `Common`, `Infrastructure`, `Features` |
| Use case | Vertical slice | `Features/<UseCase>/`: command/query, validator, handler, response, endpoint |
| Khái niệm chung | DDD shared kernel | `Shared/HRM.SharedKernel`, `Shared/HRM.ProcessKernel`, `Shared/HRM.Platform.Abstractions` |

## 1. Cây thư mục

```text
hrm/src/
├── HRM.slnx                         # solution, chia thư mục Host / Shared / Platform / Modules / Tests
├── Directory.Build.props            # net10.0, nullable, InternalsVisibleTo cho project test
├── docker-compose.yml               # giống staging/prod: hrm-api (kèm SPA), postgres, redis, qdrant + include observability
├── Host/
│   ├── HRM.Api/                     # executable DUY NHẤT chạy thật: Program.cs, middleware, auth, job nền, phục vụ SPA (wwwroot)
│   ├── HRM.AppHost/                 # chỉ dùng khi dev (Aspire): PostgreSQL, Redis, hrm-api, Vite dev server
│   └── HRM.ServiceDefaults/         # Aspire: OpenTelemetry, health check, resilience
├── Shared/
│   ├── HRM.SharedKernel/            # Entity, AggregateRoot, IDomainEvent, Result, Error, ErrorCodes — không nghiệp vụ
│   ├── HRM.ProcessKernel/           # engine process dùng chung Onboarding/Offboarding (ADR-009): mốc, offset, chặng, TimeStatus
│   └── HRM.Platform.Abstractions/   # port hạ tầng: IClock, IOutbox, IUnitOfWork, ICurrentUser, IFileStorage, IEmailSender,
│                                    # IDistributedLock; ICommand/IQuery; IEndpoint
├── Platform/
│   ├── HRM.Platform.Persistence/    # HrmDbContext duy nhất (ADR-013), schema hrm, áp cấu hình EF từ assembly module
│   ├── HRM.Platform.Infrastructure/ # adapter: clock, khoá Redis, email (Graph), file storage, pipeline MediatR, OutboxDispatcher
│   └── HRM.Platform.AI/             # M.E.AI (IChatClient + middleware), Semantic Kernel, Chroma/Qdrant, MCP server, A2A
├── Modules/                         # mỗi module = 1 class library HRM.<Module>
│   ├── IdentityAccess/              # người dùng, vai trò, phạm vi dữ liệu, OIDC, tài khoản tạm (OTP)
│   ├── Organization/                # nhân viên, phòng ban, quản lý, lịch làm việc, lịch bận
│   ├── Assets/                      # Sổ cấp phát (IAssetLedger)
│   ├── TicketManagement/            # ticket M3 (thực hiện; phê duyệt về sau)
│   ├── Onboarding/
│   ├── Offboarding/
│   ├── Notifications/               # email, thông báo trong app; tiêu thụ integration event
│   ├── Assistant/                   # gợi ý AI (HITL), agent Semantic Kernel, RAG, công bố agent A2A
│   ├── TeamsIntegration/            # kênh Teams cho ticket: Chat Bot, Adaptive Card, Message Extension (Tab ở hrm-web)
│   └── ComplianceInspection/        # thanh tra, giải trình công (giai đoạn sau)
├── Tests/
│   ├── HRM.UnitTests/               # domain + handler với port giả
│   ├── HRM.IntegrationTests/        # endpoint + PostgreSQL thật (Testcontainers)
│   └── HRM.ArchitectureTests/       # luật phụ thuộc module, thư mục, slice (NetArchTest)
├── observability/                   # OTel Collector, Loki, Tempo, Prometheus, Grafana, Aspire dashboard, Langfuse (docker)
├── teams-app/                       # gói ứng dụng Teams (manifest, icon)
└── hrm-web/                         # frontend React — xem hrm-web/README.md
```

Mỗi module có cùng bố cục:

```text
Modules/Onboarding/                  # class library HRM.Onboarding
├── HRM.Onboarding.csproj
├── Domain/                          # aggregate, value object, domain event, domain service
├── Interfaces/                      # PUBLIC duy nhất: API interface cho module khác, port, integration event
├── Common/                          # dùng chung cho nhiều feature trong module
├── Infrastructure/                  # EF Core configuration, repository, adapter cài port
├── Features/<UseCase>/              # một slice mỗi use case
└── OnboardingModule.cs              # AddOnboardingModule() và MapOnboardingEndpoints()
```

## 2. Quy tắc phụ thuộc

| Thư mục / project | Được phụ thuộc |
|---|---|
| `Domain` | `HRM.SharedKernel`; `HRM.ProcessKernel` (chỉ Onboarding, Offboarding) |
| `Interfaces` | `Domain`, `HRM.SharedKernel`, `HRM.Platform.Abstractions` |
| `Common` | `Domain`, `Interfaces` |
| `Infrastructure` | `Domain`, `Interfaces`, `Common`, `HRM.Platform.Abstractions`, `HRM.Platform.Persistence` |
| `Features` | `Domain`, `Interfaces`, `Common`, `HRM.Platform.Abstractions` — **không bao giờ** `Infrastructure` hay `HRM.Platform.Persistence` |
| Module khác | Chỉ `Interfaces` của module này |
| `HRM.Platform.*` | Không tham chiếu module nào |
| `HRM.Api` | Mọi module (chỉ gọi `Add<Module>Module()`, `Map<Module>Endpoints()`), `HRM.Platform.Infrastructure` |

- **Visibility:** mỗi module là một assembly nên compiler không tự chặn giữa các thư mục. Type trong `Domain`, `Common`, `Infrastructure`, `Features` là `internal`; chỉ `Interfaces` là `public`. `HRM.ArchitectureTests` kiểm bảng trên trong CI.
- **Giao tiếp giữa module:** gọi đồng bộ qua interface trong `Interfaces` (ví dụ `IStepTicketCallback`, `IAssetLedger`, `IBusinessCalendar`) — cùng `HrmDbContext` nên cùng transaction; hoặc bất đồng bộ qua integration event ghi vào outbox.
- **Một HrmDbContext:** khác Strata (mỗi module tự lo persistence), HRM giữ một context (ADR-013) để các thao tác xuyên module như hoàn thành ticket + ghi Sổ cấp phát + cập nhật chặng nằm trong một transaction. Mỗi module chỉ khai báo `IEntityTypeConfiguration` trong `Infrastructure/Persistence/` của mình; bảng có tiền tố theo module (`onb_`, `ofb_`, `tkt_`, `shared_`).
- **`HRM.ProcessKernel`** là phần shared kernel đã thống nhất giữa Onboarding và Offboarding. Chỉ chứa khối xây dựng chung; quy tắc riêng (thời hạn báo trước, giấy tờ người mới) ở module.

## 3. Vertical slice

Ví dụ `completeTicket` (module TicketManagement):

```text
Modules/TicketManagement/
├── Domain/ExecutionTicket.cs                    # aggregate: Accept, Decline, Dispatch, Complete
├── Interfaces/
│   ├── Ports/ITicketRepository.cs
│   ├── IStepTicketCallback.cs                   # module nguồn (Onboarding/Offboarding) cài đặt
│   └── Events/TicketCompletedIntegrationEvent.cs
├── Infrastructure/Persistence/
│   ├── ExecutionTicketConfiguration.cs          # bảng tkt_ticket, cột version
│   └── TicketRepository.cs
└── Features/CompleteTicket/
    ├── CompleteTicketCommand.cs                 # ICommand<ExecutionTicketResponse>; tên = operationId + Command
    ├── CompleteTicketValidator.cs               # FluentValidation: định dạng mã tài sản, trùng mã
    ├── CompleteTicketHandler.cs                 # phạm vi người gọi, ticket.Complete(), IAssetLedger, callback, outbox
    ├── ExecutionTicketResponse.cs
    └── CompleteTicketEndpoint.cs                # MapPost("/tickets/execution/{ticketId}/complete")
```

```csharp
// Features/CompleteTicket/CompleteTicketEndpoint.cs (minh hoạ)
internal sealed class CompleteTicketEndpoint : IEndpoint
{
    public void Map(IEndpointRouteBuilder app) =>
        app.MapPost("/tickets/execution/{ticketId:long}/complete",
                async (long ticketId, CompleteTicketBody body, ISender sender, CancellationToken ct) =>
                    (await sender.Send(new CompleteTicketCommand(ticketId, body.AssetCodes, body.Note), ct)).ToHttpResult())
            .WithName("completeTicket")
            .WithTags("Tickets")
            .RequireAuthorization();
}
```

Quy tắc slice:

- Một command/query, một handler, một response, một file endpoint; command có validator.
- Tên request = `operationId` trong OpenAPI + `Command`/`Query`; `.WithName(operationId)` để OpenAPI sinh ra khớp hợp đồng.
- Endpoint không chứa nghiệp vụ: map HTTP → request, `Result` → HTTP (`ToHttpResult()` ở `Common/`, ProblemDetails + `errorCode` + `violations[]`).
- Handler không dùng EF Core, `DbContext`, kiểu HTTP. Kiểm phạm vi dữ liệu ở handler qua `ICurrentUser` và port của module.
- Slice không gọi slice khác. Logic dùng chung ≥ 2 slice mới chuyển vào `Domain`, `Common` hoặc sau một port.
- Hiệu ứng phụ (email, thông báo) đi qua outbox trong cùng transaction.

Pipeline MediatR (ADR-014): Logging → Authorization (vai trò) → Validation → Transaction + Outbox. Đặt trong `HRM.Platform.Infrastructure`, đăng ký bởi `AddPlatform()`.

## 4. Điểm vào duy nhất

`Host/HRM.Api/Program.cs` là điểm vào duy nhất: `AddPlatform()` → `Add<Module>Module()` cho từng module → `MapGroup("/api/v1")` → `Map<Module>Endpoints()` → `MapFallbackToFile("index.html")` cho SPA. Job nền (outbox, nhắc việc, chuyển trạng thái sau LWD) là `BackgroundService` đăng ký trong cùng tiến trình, có khoá Redis (ADR-015). Không có project Worker riêng.

## 5. Redis, AI, quan sát, Teams

| Chủ đề | Cách làm | ADR |
|---|---|---|
| **Redis** | `AddRedisDistributedCache("redis")`: khoá job (`IDistributedLock`), cache phản hồi model/embedding, cache đọc ngắn hạn. Không giữ dữ liệu duy nhất. | 021 |
| **Microsoft.Extensions.AI** | `IChatClient`/`IEmbeddingGenerator`, middleware: che dữ liệu → cache Redis → gọi tool → OpenTelemetry → log. Nhà cung cấp tương thích OpenAI, cấu hình `Ai:*`. | 019 |
| **Semantic Kernel** | `AddKernel()` trên `IChatClient`; plugin, agent chỉ trong `Modules/Assistant/Infrastructure`. | 019 |
| **Vector DB** | Port `IKnowledgeIndex`: ChromaDB khi dev (AppHost), **Qdrant** ở staging, production (`Ai:VectorStore:Provider`, `appsettings.{Staging,Production}.json`). | 019 |
| **MCP** | `/mcp` (Streamable HTTP). Slice thêm `<UseCase>Tool.cs` (`[McpServerToolType]`) gửi cùng command — quyền kiểm trong handler. Bật bằng `Ai:Mcp:Enabled` sau khi có xác thực. | 019 |
| **A2A** | Agent Card + task endpoint cho agent của `Assistant` (A2A.AspNetCore, preview). | 019 |
| **OpenTelemetry** | `HRM.ServiceDefaults` thu log, metric, trace (nguồn `HRM.*`, M.E.AI, SK, MCP) → OTLP. AppHost: Aspire dashboard; thêm `Observability:CollectorEndpoint` để xuất song song tới collector. Docker: collector → Loki/Tempo/Prometheus/Grafana + Aspire dashboard + Langfuse. | 020 |
| **Langfuse** | Quan sát AI agent: collector lọc span GenAI gửi `/api/public/otel`. `observability/langfuse`, profile `langfuse`. | 020 |
| **Teams** | `Modules/TeamsIntegration` (Microsoft 365 Agents SDK), `/api/messages`; Tab = trang React `/teams/tickets`; gói `teams-app/`. | 022 |

Telemetry tự đặt tên: `ActivitySource`/`Meter` `HRM.<Module>`; không ghi prompt, dữ liệu cá nhân vào span, log.

## 6. Chạy

| Cách | Lệnh |
|---|---|
| Dev đầy đủ (Aspire) | `dotnet run --project Host/HRM.AppHost` — mở dashboard, chạy PostgreSQL, Redis, hrm-api, Vite |
| Chỉ hạ tầng | `docker compose up postgres redis` rồi `dotnet run --project Host/HRM.Api` và `npm run dev` trong `hrm-web` |
| Dev + Grafana | `docker compose -f observability/docker-compose.yml up -d`, đặt user-secret AppHost `Observability:CollectorEndpoint=http://localhost:4317` |
| Dev + Langfuse | thêm `--profile langfuse` và `OTELCOL_EXTRA_CONFIG=/etc/otelcol/langfuse.yaml` (xem `observability/.env.example`) |
| Giống staging / production | `docker compose up -d --build` — Dockerfile build SPA vào `wwwroot`; Qdrant, collector, LGTM chạy kèm |

## 7. Việc Sprint 1 còn phải thêm

Package chưa khai báo vì cần chọn phiên bản khi có mạng: `Microsoft.AspNetCore.Authentication.JwtBearer`, `Microsoft.EntityFrameworkCore.Design` (migration), `EFCore.NamingConventions` (snake_case) hoặc convention tự viết, `FluentValidation.DependencyInjectionExtensions`, `Testcontainers.PostgreSql`, `Microsoft.AspNetCore.Mvc.Testing`, `NetArchTest.Rules`; Teams: `Microsoft.Agents.Hosting.AspNetCore`, `Microsoft.Agents.Extensions.Teams` (cùng phiên bản). Tag image Docker đã ghim — kiểm lại trước khi nâng (Aspire dashboard, Langfuse, ChromaDB). MediatR 13+ dùng giấy phép thương mại (miễn phí cho cá nhân, doanh nghiệp nhỏ) — cấu hình `LicenseKey` hoặc cân nhắc dispatcher tự viết.
