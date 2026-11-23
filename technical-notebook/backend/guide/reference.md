# Tài liệu tham khảo

## Quyết định kiến trúc (ADR)

Nguồn đầy đủ: [arc42 mục 9](../../../onboarding/docs/architecture/arc42/09-architecture-decisions.md). Bảng dưới là tóm tắt để tra nhanh.

| ADR | Chủ đề | Ảnh hưởng tới backend |
|---|---|---|
| 001 | Frontend React SPA | `hrm-web`, không phải Blazor |
| 002 | Backend ASP.NET Core, modular monolith | Một tiến trình `HRM.Api` |
| 003 | REST + OpenAPI, contract-first, Problem Details | [swagger.md](swagger.md), [api.md](api.md) |
| 004 | PostgreSQL | [database.md](database.md) |
| 005 | Ticket thực hiện dùng nền tảng ticket M3 | Module `TicketManagement` |
| 006 | Hạn và trạng thái thời gian tính ở backend | `TimeStatusCalculator`, không lưu |
| 007 | AI Gateway | [ai-platform.md](ai-platform.md) |
| 008 | Tệp trên object storage mã hoá | `IFileStorage` (chưa cài đặt) |
| 013 | EF Core 10 + Npgsql, một DbContext | [database.md](database.md) |
| 014 | MediatR + FluentValidation theo operationId | [api.md](api.md) |
| 015 | Một gói triển khai cho một người vận hành | [background-jobs.md](background-jobs.md), [../operations/deployment.md](../../operations/deployment.md) |
| 016 | Xác thực OIDC, phân quyền trong HRM | Phân quyền trong [api.md](api.md) |
| 017 | Chiến lược kiểm thử | [testing.md](testing.md) |
| 018 | Tổ chức mã: modular monolith + clean architecture + vertical slice | [api.md](api.md) |
| 019 | Nền tảng AI: M.E.AI, Semantic Kernel, ChromaDB/Qdrant, MCP, A2A | [ai-platform.md](ai-platform.md), [vector-store.md](vector-store.md) |
| 020 | Quan sát: OpenTelemetry | [../observability/observability-usage.md](../../observability/observability-usage.md) |
| 021 | Redis | [redis.md](redis.md) |
| 022 | Kênh Teams cho ticket | Module `TeamsIntegration` |
| 023 | Ranh giới module và quyền sở hữu entity | Port trong `Domain/Repositories` |
| 024 | Hạ tầng dùng chung, trừu tượng bằng interface | `HRM.Platform.Abstractions` |
| 025 | Giao tiếp giữa module: gọi đồng bộ qua interface | `Interfaces` |
| 026 | Transactional outbox | [outbox.md](outbox.md) |
| 027 | Background job | [background-jobs.md](background-jobs.md) |
| 028 | Domain thuần, cấu hình EF bằng Fluent API, mapper trong Common | [database.md](database.md), [api.md](api.md) |
| 029 | Ranh giới transaction | `IUnitOfWork`, một lần lưu cho mỗi use case |
| 030 | Redis và pub/sub: vai trò và giới hạn | [redis.md](redis.md) |

## Thư viện chính

| Thư viện | Phiên bản trong repo | Trang chính thức |
|---|---|---|
| .NET | 10.0 (SDK 10.0.404 đã kiểm) | https://learn.microsoft.com/dotnet/ |
| ASP.NET Core, minimal API | 10.0 | https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis |
| EF Core | 10.0.15 | https://learn.microsoft.com/ef/core/ |
| Npgsql EF Core Provider | 10.0.3 | https://www.npgsql.org/efcore/ |
| MediatR | 15.0.0 | https://github.com/LuckyPennySoftware/MediatR (có điều khoản giấy phép từ v13, xem [src/README.md](../../../src/README.md) mục 7) |
| FluentValidation | 12.2.0 | https://docs.fluentvalidation.net/ |
| OpenTelemetry .NET | 1.17.0 | https://opentelemetry.io/docs/languages/net/ |
| .NET Aspire | 13.6.5 | https://learn.microsoft.com/dotnet/aspire/ |
| Microsoft.Extensions.AI | 10.11.0 | https://learn.microsoft.com/dotnet/ai/ |
| Semantic Kernel | theo gói `Microsoft.SemanticKernel` | https://learn.microsoft.com/semantic-kernel/ |
| ModelContextProtocol | 2.4.0 | https://modelcontextprotocol.io/ |
| StackExchange.Redis | 3.4.35 | https://stackexchange.github.io/StackExchange.Redis/ |
| xUnit | 2.9.3 | https://xunit.net/ |
| Microsoft.AspNetCore.Authentication.JwtBearer | 10.0.15 | https://learn.microsoft.com/aspnet/core/security/authentication/ |

## Hạ tầng

| Thành phần | Phiên bản | Tài liệu |
|---|---|---|
| PostgreSQL | 18.7 | https://www.postgresql.org/docs/18/ |
| Redis | 8.10.3 | https://redis.io/docs/ |
| Qdrant | 1.19.0 | [query points](https://api.qdrant.tech/api-reference/search/query-points), [payload indexes](https://qdrant.tech/documentation/manage-data/indexing/) |
| ChromaDB | 1.5.9 | https://docs.trychroma.com/ |
| OpenTelemetry Collector Contrib | 0.143.0 | https://opentelemetry.io/docs/collector/ |
| Grafana, Tempo, Loki, Prometheus | Grafana 12.3.0, Tempo 2.9.0, Loki 3.5.12, Prometheus 3.5.0 | https://grafana.com/docs/ |
| Aspire dashboard | 13.6 | https://learn.microsoft.com/dotnet/aspire/fundamentals/dashboard/overview |

## Tài liệu dự án

- [README.md](../../../README.md) và [src/README.md](../../../src/README.md): cấu trúc và quy tắc backend.
- [RUNNING_LOCAL_BACKEND.MD](../../../src/RUNNING_LOCAL_BACKEND.MD): chạy backend.
- [onboarding/docs/api/openapi.yaml](../../../onboarding/docs/api/openapi.yaml): hợp đồng API.
- [onboarding/docs/requirements/business-rules.md](../../../onboarding/docs/requirements/business-rules.md): quy tắc nghiệp vụ.
- [onboarding/docs/specs/](../../../onboarding/docs/specs/): đặc tả theo tính năng.
- [../../DEV_GUIDE.md](../../DEV_GUIDE.md): điểm bắt đầu cho dev.
