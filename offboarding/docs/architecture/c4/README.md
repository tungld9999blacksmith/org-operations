# C4 Model — HRM · Offboarding

> **Status:** Architecture baseline (stack chốt 22/11/2026: React + ASP.NET Core API) · **Audience:** developers, reviewers, and maintainers

The documentation proceeds from the outside in. Every node has a **name**, **type** (`Person`, `Software System`, `Container`, `Component`), technology where relevant, and a short description.

```mermaid
flowchart LR
    C1["C1 · System Context<br/><small>Who uses the system?</small>"]
    C2["C2 · Container<br/><small>What runtime units make up the system?</small>"]
    C3["C3 · Component<br/><small>How is the backend decomposed?</small>"]
    C4["C4 · Code<br/><small>Feature cốt lõi</small>"]
    C1 --> C2 --> C3 --> C4
```

| Level | Document | Scope |
|---|---|---|
| C1 | [System Context](01-system-context.md) | 5 nhóm người dùng; SSO, Email/Teams, Payroll, AI, hệ thống dự án |
| C2 | [Container](02-container.md) | Dùng chung container HRM (React SPA, `hrm-api` có job nền, PostgreSQL, Redis, kho tệp); job khoá tài khoản, xuất quyết toán |
| C3 | [Component](03-component.md) | Resignation, Planning, Handover, Recovery, Clearance & Settlement, Exit Interview, Privacy Filter |
| C4 | [Code](04-code.md) | Đổi LWD; phản hồi hạng mục bàn giao |

## Implementation Status

| Unit | Actual status |
|---|---|
| React SPA | PROTOTYPE ONLY — `hrm/src/hrm-web`, dữ liệu mẫu |
| hrm-api (API + job nền) | NOT STARTED — khung `HRM.slnx` có sẵn |
| Database | Schema design only ([05-data-model.md](../../05-data-model.md)) |

## Color Conventions

- Dark blue: the primary unit being described.
- Light blue: a neighboring element in the same system.
- Gray: a user or element outside the boundary being zoomed.
- Dashed line: a Software System or Container boundary.

See also: [Use Case Diagram](../../03-use-cases.md#use-case-diagram) · [arc42](../arc42/README.md).
