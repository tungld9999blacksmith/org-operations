# Detailed UML — HRM · Offboarding

> **Status:** Step 6 — thiết kế mức mã cho ASP.NET Core (.NET 10) + React; chưa có mã backend

Engine process (chặng, kết quả, việc chuẩn bị, tính hạn), ticket M3, AI Gateway và pipeline dùng chung với Onboarding — xem [UML Onboarding](../../../../onboarding/docs/architecture/uml/README.md). Tài liệu này chỉ mô tả phần riêng.

| Tài liệu | Nội dung |
|---|---|
| [Class diagrams](01-class-diagrams.md) | Hồ sơ offboarding theo LWD, Handover |
| [Sequence diagrams](02-sequence-diagrams.md) | Tạo hồ sơ từ Sổ cấp phát, đổi LWD, phản hồi hạng mục, clearance, đóng hồ sơ |
| [Remaining class diagrams](03-additional-class-diagrams.md) | Resignation, Recovery, Clearance & Settlement, Exit interview, Privacy Filter |
| [API traceability and sequences](03-api-traceability.md) | 53 operation → use case, owner, phân quyền, mẫu runtime S01–S07 |
| [Master traceability](../../traceability/master-traceability.md) | Requirements mapped across screens, C4, API, database, modules, and tests |
| [Folder structure](../../07-folder-structure.md) | Target frontend and backend structure |

## Relationship to C4 and arc42

- C4 Level 3 describes architectural components and their major responsibilities.
- C4 Level 4 ([04-code](../c4/04-code.md)) describes code-level dependency patterns.
- UML documents classes, methods, and call order.
- The arc42 Runtime View ([06](../arc42/06-runtime-view.md)) provides broader system-wide runtime scenarios.

The [API specification](../../api/openapi.yaml) is the source of truth for HTTP paths, requests, responses, and the security scheme.
