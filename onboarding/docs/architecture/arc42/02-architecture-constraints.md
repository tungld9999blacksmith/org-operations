# 2. Architecture Constraints

Only constraints grounded in the repository or architecture baseline are included. Do not invent deadlines or budget. The team size was confirmed by the project owner on 2026-11-22.

## 2.1 Technical Constraints

| Constraint | Source | Type |
| ---------- | ------ | ---- |
| Frontend = **React 19 + TypeScript + Vite** (`hrm/src/hrm-web`) | ADR-001 | DECISION |
| Backend = **ASP.NET Core, .NET 10**, solution `hrm/src/HRM.slnx` | ADR-002 | DECISION |
| API = **REST, OpenAPI 3.0 contract-first, Problem Details** | ADR-003, [openapi.yaml](../../api/openapi.yaml) | DECISION |
| Database = **PostgreSQL 18.7**, schema `hrm`; EF Core 10 + Npgsql | ADR-004, ADR-013, `HRM.AppHost` | DECISION |
| Cache, distributed locks = **Redis 8.10.3** | ADR-015, `HRM.AppHost` | DECISION |
| Application libraries = **MediatR 15, FluentValidation 12** | ADR-014, `HRM.Application.csproj` | FACT |
| Development runs with **.NET Aspire** (`HRM.AppHost`); production Docker Compose | ADR-015 | DECISION |
| Execution tickets run on the **M3 ticket platform** | ADR-005, `hrm/ticket` | DECISION |
| The UI follows the **HRM design system** (prefix `hrm-`, violet + sapphire cho AI) | `hrm/design-system`, CLAUDE.md | FACT |

## 2.2 Organizational Constraints

| Constraint | Source |
| ---------- | ------ |
| AI only drafts and suggests; it does not send, approve, confirm, or calculate figures (AI-1…AI-5) | Ticket spec v2.0, BR-COM-01 |
| No assistant chat (under review) | BR-COM-04, meeting of 15/11, Q-27 |
| The legal basis (Bộ luật Lao động 2019 — Labor Code 2019, Luật 91/2025/QH15 — Personal Data Protection Law) must be confirmed by Legal | Q-14 |
| Project documents are stored in `Documents/projects/human-resource/hrm` | Project convention |
| **One person** develops, tests, and operates | Project owner, 2026-11-22 |
| Consequences: modular monolith in one deployment package, automated tests instead of a tester, P1 scope first | ADR-015, ADR-017, [09-step-7-readiness](../../09-step-7-readiness.md) |

## 2.3 Conventions

| Convention | Details |
| ---------- | ------- |
| Role enum | `ONB_HR`, `ONB_HR_ADMIN`, `NEW_HIRE`, `LINE_MANAGER`, `BUDDY`, `SUPPORT_STAFF`, `SUPPORT_LEAD` |
| Process status | `DRAFT`, `RUNNING`, `DONE` |
| Case status | `PREPARING`, `READY_DAY1`, `INTEGRATING`, `CLOSED`, `CANCELLED` |
| Time status | `ON_TRACK`, `DUE_SOON`, `OVERDUE`, `DONE_ON_TIME`, `DONE_LATE` |
| Business IDs | `F-ONB-xx`, `UC-ONB-xx`, `US-ONB-xx`, `BR-ONB-xx`, `P/D/M-ONB-xx` |
| Routes | `/onboarding/*`, `/portal/*`, `/team/onboarding/*`, `/tickets/*`; API `/api/v1/onboarding/*` |
| Date and time | Stored in UTC; displayed in `Asia/Ho_Chi_Minh`, `dd/mm/yyyy`, 24h |

## 2.4 Business Constraints

| Constraint | Details |
| ---------- | ------- |
| Deadlines in working days | Deadlines follow the working calendar relative to D0 (BR-ONB-03) |
| Contract signed before work starts | Labor Code 2019, Art. 13, 14 (BR-ONB-08) |
| Original documents are not kept | Labor Code 2019, Art. 17 (BR-DOC-06) |
| Consent to data processing before documents are uploaded | Luật 91/2025/QH15 (Personal Data Protection Law) (BR-DOC-01) |
