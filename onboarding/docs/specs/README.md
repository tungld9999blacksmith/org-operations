# Specs — Onboarding

Spec chi tiết cho các increment ở [09-step-7-readiness](../09-step-7-readiness.md). Mỗi feature có 4 file: chức năng (ff), entity, API, frontend. Viết spec trước khi bắt đầu sprint tương ứng.

## Danh sách

| Sprint | Feature | FF | Entity | API | FE |
|---|---|---|---|---|---|
| 2 | FEAT-ONB-001 Lập và phát hành process | [ff](uk-001-sprint-2-spec.ff.md) | [ENT-ONB-001 OnboardingProcess](uk-001-sprint-2-spec.entity.md) | [publishProcess](uk-001-sprint-2-spec.api.md) | [P-ONB-03](uk-001-sprint-2-spec.fe.md) |
| 3 | FEAT-ONB-002 Chỉ định phụ trách, ticket thực hiện | [ff](uk-002-sprint-3-spec.ff.md) | [ENT-TKT-001 ExecutionTicket](uk-002-sprint-3-spec.entity.md) | [completeTicket](uk-002-sprint-3-spec.api.md) | [P-ONB-09/10](uk-002-sprint-3-spec.fe.md) |
| 4 | AGT-ONB-001 Agent trong việc checklist | — | — | — | [agent](aa-001-sprint-4-spec.agent.md) |

Chưa viết: Sprint 4 (theo dõi, nhắc việc, mail), Sprint 7 (cổng người mới, tài liệu). Mỗi API còn lại chỉ cần spec riêng khi có quy tắc nghiệp vụ không nằm hết trong [openapi.yaml](../api/openapi.yaml) và [06-acceptance-criteria](../06-acceptance-criteria.md).

## Quy ước

| Mục | Quy ước |
|---|---|
| Tên file | `uk-NNN-sprint-S-spec.{ff,entity,api,fe}.md` (feature); `aa-NNN-sprint-S-spec.agent.md` (AI agent) |
| ID | `FEAT-ONB-NNN`, `ENT-ONB-NNN` / `ENT-TKT-NNN`, `AGT-ONB-NNN` |
| Mã lỗi | Chỉ dùng mã trong [api/README](../api/README.md) |
| Trạng thái | Draft → Reviewed → Approved (bảng Approval cuối file) |
| Nguồn sự thật | Hợp đồng HTTP: `openapi.yaml`; quy tắc: [business-rules](../requirements/business-rules.md); spec giải thích cách làm |
