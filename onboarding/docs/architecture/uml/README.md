# Detailed UML — HRM · Onboarding

> **Status:** Step 6 — thiết kế mức mã cho ASP.NET Core (.NET 10) + React; chưa có mã backend

| Tài liệu | Nội dung |
|---|---|
| [Class diagrams](01-class-diagrams.md) | Engine process + Processes (soạn, phát hành), Execution tickets (M3) |
| [Sequence diagrams](02-sequence-diagrams.md) | Phát hành process, đổi D0, hoàn thành ticket cấp phát, từ chối ticket, đánh done kết quả — kèm nhánh lỗi |
| [Remaining class diagrams](03-additional-class-diagrams.md) | Documents + Portal, Tracking + Mail, Templates + Integration, AI Gateway, pipeline dùng chung |
| [API traceability and sequences](03-api-traceability.md) | 61 operation → use case, owner, phân quyền, mẫu runtime S01–S08 |
| [Master traceability](../../traceability/master-traceability.md) | Requirements mapped across screens, C4, API, database, modules, and tests |
| [Folder structure](../../07-folder-structure.md) | Target frontend and backend structure |

## Relationship to C4 and arc42

- C4 Level 3 describes architectural components and their major responsibilities.
- C4 Level 4 ([04-code](../c4/04-code.md)) describes code-level dependency patterns.
- UML documents classes, methods, and call order.
- The arc42 Runtime View ([06](../arc42/06-runtime-view.md)) provides broader system-wide runtime scenarios.

The [API specification](../../api/openapi.yaml) is the source of truth for HTTP paths, requests, responses, and the security scheme.
