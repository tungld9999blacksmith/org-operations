# References

## Architecture decisions (ADR)

Full source: [arc42 section 9](../../../onboarding/docs/architecture/arc42/09-architecture-decisions.md). The table below is a summary for quick lookup.

| ADR | Topic | Effect on the backend |
|---|---|---|
| 001 | Frontend React SPA | `hrm-web`, not Blazor |
| 002 | ASP.NET Core backend, modular monolith | One process `HRM.Api` |
| 003 | REST + OpenAPI, contract-first, Problem Details | [swagger.md](swagger.md), [api.md](api.md) |
| 004 | PostgreSQL | [database.md](database.md) |
| 005 | Execution tickets use the M3 ticket platform | Module `TicketManagement` |
| 006 | Due dates and time status are calculated in the backend | `TimeStatusCalculator`, not stored |
| 007 | AI Gateway | [ai-platform.md](ai-platform.md) |
| 008 | Files in encrypted object storage | `IFileStorage` (not implemented) |
| 013 | EF Core 10 + Npgsql, one DbContext | [database.md](database.md) |
| 014 | MediatR + FluentValidation per operationId | [api.md](api.md) |
| 015 | One deployment package for one operator | [background-jobs.md](background-jobs.md), [../operations/deployment.md](../../operations/deployment.md) |
| 016 | OIDC authentication, authorization in HRM | Permissions in [api.md](api.md) |
| 017 | Test strategy | [testing.md](testing.md) |
| 018 | Code organization: modular monolith + clean architecture + vertical slice | [api.md](api.md) |
| 019 | AI platform: M.E.AI, Semantic Kernel, ChromaDB/Qdrant, MCP, A2A | [ai-platform.md](ai-platform.md), [vector-store.md](vector-store.md) |
| 020 | Observability: OpenTelemetry | [../observability/observability-usage.md](../../observability/observability-usage.md) |
| 021 | Redis | [redis.md](redis.md) |
| 022 | Teams channel for tickets | Module `TeamsIntegration` |
| 023 | Module boundaries and entity ownership | Ports in `Domain/Repositories` |
| 024 | Shared infrastructure behind interfaces | `HRM.Platform.Abstractions` |
| 025 | Communication between modules: synchronous calls through interfaces | `Interfaces` |
| 026 | Transactional outbox | [outbox.md](outbox.md) |
| 027 | Background job | [background-jobs.md](background-jobs.md) |
| 028 | Pure domain, EF configuration with Fluent API, mappers in Common | [database.md](database.md), [api.md](api.md) |
| 029 | Transaction boundaries | `IUnitOfWork`, one save per use case |
| 030 | Redis and pub/sub: role and limits | [redis.md](redis.md) |

## Main libraries

| Library | Version in the repo | Official site |
|---|---|---|
| .NET | 10.0 (SDK 10.0.404 verified) | https://learn.microsoft.com/dotnet/ |
| ASP.NET Core, minimal API | 10.0 | https://learn.microsoft.com/aspnet/core/fundamentals/minimal-apis |
| EF Core | 10.0.15 | https://learn.microsoft.com/ef/core/ |
| Npgsql EF Core Provider | 10.0.3 | https://www.npgsql.org/efcore/ |
| MediatR | 15.0.0 | https://github.com/LuckyPennySoftware/MediatR (has license terms since v13, see [src/README.md](../../../src/README.md) section 7) |
| FluentValidation | 12.2.0 | https://docs.fluentvalidation.net/ |
| OpenTelemetry .NET | 1.17.0 | https://opentelemetry.io/docs/languages/net/ |
| .NET Aspire | 13.6.5 | https://learn.microsoft.com/dotnet/aspire/ |
| Microsoft.Extensions.AI | 10.11.0 | https://learn.microsoft.com/dotnet/ai/ |
| Semantic Kernel | by package `Microsoft.SemanticKernel` | https://learn.microsoft.com/semantic-kernel/ |
| ModelContextProtocol | 2.4.0 | https://modelcontextprotocol.io/ |
| StackExchange.Redis | 3.4.35 | https://stackexchange.github.io/StackExchange.Redis/ |
| xUnit | 2.9.3 | https://xunit.net/ |
| Microsoft.AspNetCore.Authentication.JwtBearer | 10.0.15 | https://learn.microsoft.com/aspnet/core/security/authentication/ |

## Infrastructure

| Component | Version | Documentation |
|---|---|---|
| PostgreSQL | 18.7 | https://www.postgresql.org/docs/18/ |
| Redis | 8.10.3 | https://redis.io/docs/ |
| Qdrant | 1.19.0 | [query points](https://api.qdrant.tech/api-reference/search/query-points), [payload indexes](https://qdrant.tech/documentation/manage-data/indexing/) |
| ChromaDB | 1.5.9 | https://docs.trychroma.com/ |
| OpenTelemetry Collector Contrib | 0.143.0 | https://opentelemetry.io/docs/collector/ |
| Grafana, Tempo, Loki, Prometheus | Grafana 12.3.0, Tempo 2.9.0, Loki 3.5.12, Prometheus 3.5.0 | https://grafana.com/docs/ |
| Aspire dashboard | 13.6 | https://learn.microsoft.com/dotnet/aspire/fundamentals/dashboard/overview |

## Project documents

- [README.md](../../../README.md) and [src/README.md](../../../src/README.md): backend structure and rules.
- [RUNNING_LOCAL_BACKEND.MD](../../../src/RUNNING_LOCAL_BACKEND.MD): run the backend.
- [onboarding/docs/api/openapi.yaml](../../../onboarding/docs/api/openapi.yaml): API contract.
- [onboarding/docs/requirements/business-rules.md](../../../onboarding/docs/requirements/business-rules.md): business rules.
- [onboarding/docs/specs/](../../../onboarding/docs/specs/): specifications by feature.
- [../../DEV_GUIDE.md](../../DEV_GUIDE.md): starting point for developers.
