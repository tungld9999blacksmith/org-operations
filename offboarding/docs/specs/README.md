# Specs — Offboarding

Spec chi tiết cho các increment ở [09-step-7-readiness](../09-step-7-readiness.md). Quy ước giống [Onboarding specs](../../../onboarding/docs/specs/README.md).

## Danh sách

| Sprint | Feature | FF | Entity | API | FE |
|---|---|---|---|---|---|
| 5 | FEAT-OFB-001 Hồ sơ theo LWD | [ff](uk-001-sprint-5-spec.ff.md) | [ENT-OFB-001 OffboardingProcess + Leaver](uk-001-sprint-5-spec.entity.md) | [changeLastWorkingDay](uk-001-sprint-5-spec.api.md) | [P-OFB-02](uk-001-sprint-5-spec.fe.md) |
| 6 | FEAT-OFB-002 Bàn giao | [ff](uk-002-sprint-6-spec.ff.md) | [ENT-OFB-002 HandoverItem](uk-002-sprint-6-spec.entity.md) | [respondHandoverItem](uk-002-sprint-6-spec.api.md) | [P-OFB-07](uk-002-sprint-6-spec.fe.md) |

Dùng chung từ Onboarding: [ENT-TKT-001 ExecutionTicket](../../../onboarding/docs/specs/uk-002-sprint-3-spec.entity.md), [completeTicket](../../../onboarding/docs/specs/uk-002-sprint-3-spec.api.md).

Chưa viết: đóng hồ sơ, clearance (Sprint 6 — đủ thông tin ở [06-acceptance-criteria](../06-acceptance-criteria.md)); đơn nghỉ việc, quyết toán, giấy tờ (Sprint 8 — chờ D-OFB-01, 03, 05).

## Quy ước

| Mục | Quy ước |
|---|---|
| Tên file | `uk-NNN-sprint-S-spec.{ff,entity,api,fe}.md` |
| ID | `FEAT-OFB-NNN`, `ENT-OFB-NNN` |
| Mã lỗi | Chỉ dùng mã trong [api/README](../api/README.md) |
