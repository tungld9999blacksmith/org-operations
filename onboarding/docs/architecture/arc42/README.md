# HRM · Onboarding — arc42 Architecture Documentation

> **Status:** Baseline (stack decided 2026-11-22: ASP.NET Core API + React) · **Audience:** developers, reviewers, and maintainers

This documentation uses arc42 to explain goals, constraints, decisions, and runtime scenarios. C4 Mermaid diagrams provide the primary structural views; arc42 does not define a separate architecture.

```mermaid
flowchart LR
    goals["1–2<br/>Goals & constraints"]
    context["3<br/>Context · C4 C1"]
    strategy["4<br/>Strategy"]
    blocks["5<br/>Building blocks · C4 C2/C3"]
    runtime["6–7<br/>Runtime & deployment"]
    quality["8–12<br/>Concepts, ADRs, quality, risks"]
    goals --> context --> strategy --> blocks --> runtime --> quality
    style context fill:#1168bd,color:#fff
    style blocks fill:#1168bd,color:#fff
```

## Contents

| Section | Content |
|---|---|
| 1 | [Introduction and Goals](01-introduction-and-goals.md) |
| 2 | [Architecture Constraints](02-architecture-constraints.md) |
| 3 | [Context and Scope](03-context-and-scope.md) |
| 4 | [Solution Strategy](04-solution-strategy.md) |
| 5 | [Building Block View](05-building-block-view.md) |
| 6 | [Runtime View](06-runtime-view.md) |
| 7 | [Deployment View](07-deployment-view.md) |
| 8 | [Cross-cutting Concepts](08-crosscutting-concepts.md) |
| 9 | [Architecture Decisions](09-architecture-decisions.md) |
| 10 | [Quality Requirements](10-quality-requirements.md) |
| 11 | [Risks and Technical Debt](11-risks-and-technical-debt.md) |
| 12 | [Glossary](12-glossary.md) |

## Baseline

- **Current:** static HTML prototype and a React version with sample data (`hrm/src/hrm-web`); the backend has only a solution skeleton (`HRM.slnx`, Aspire, PostgreSQL, Redis) and no business endpoints yet.
- **Target:** React SPA → `hrm-api` (ASP.NET Core .NET 10, modular monolith, background jobs in the same process) → PostgreSQL 18.7 schema `hrm` + Redis + S3-compatible file storage (MinIO local, AWS S3 production).
- **Principle:** the backend is the only trust boundary; deadlines, time status, and permissions are decided by the backend; AI only suggests, through the AI Gateway.
- **Deferred deployment choices:** server location, IdP, AWS S3 production region, data region for OCR/AI, RPO/RTO.

Related: [C4 C1 → C3](../c4/README.md) · [Use Case Diagram](../../03-use-cases.md#use-case-diagram).
