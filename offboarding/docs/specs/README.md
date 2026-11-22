# Specs — Offboarding

Spec chi tiết cho các increment ở [09-step-7-readiness](../09-step-7-readiness.md). Quy ước giống [Onboarding specs](../../../onboarding/docs/specs/README.md).

## Danh sách

| Sprint | Feature | FF | Entity | API | FE |
|---|---|---|---|---|---|
| 5 | FEAT-OFB-001 Hồ sơ theo LWD | [ff](./offboarding-case-by-lwd/us-001.ff.md) | [ENT-OFB-001 OffboardingProcess + Leaver](./offboarding-case-by-lwd/us-001.entity.md) | [changeLastWorkingDay](./offboarding-case-by-lwd/us-001.api.md) | [P-OFB-02](./offboarding-case-by-lwd/us-001.fe.md) |
| 5 | FEAT-OFB-003 Thu hồi tài sản và quyền truy cập | [ff](./asset-and-access-recovery/us-003.ff.md) | [ENT-OFB-003 ReturnItem + AccessRevocation](./asset-and-access-recovery/us-003.entity.md) | [recordAssetReturn, completeAccessRevocation](./asset-and-access-recovery/us-003.api.md) | [P-OFB-02/09](./asset-and-access-recovery/us-003.fe.md) |
| 6 | FEAT-OFB-002 Bàn giao | [ff](./handover/us-002.ff.md) | [ENT-OFB-002 HandoverItem](./handover/us-002.entity.md) | [respondHandoverItem](./handover/us-002.api.md) | [P-OFB-07](./handover/us-002.fe.md) |
| 6 | FEAT-OFB-004 Clearance, đóng hồ sơ, tiến độ chung | [ff](./clearance-and-case-closure/us-004.ff.md) | [ENT-OFB-004 Clearance + Closure](./clearance-and-case-closure/us-004.entity.md) | [submitClearance, closeOffboarding](./clearance-and-case-closure/us-004.api.md) | [P-OFB-08/09](./clearance-and-case-closure/us-004.fe.md) |
| 8 | FEAT-OFB-005 Đơn nghỉ việc, quyết toán, giấy tờ | [ff](./resignation-settlement-documents/us-005.ff.md) | [ENT-OFB-005 Resignation + Settlement + Document](./resignation-settlement-documents/us-005.entity.md) | [createResignationRequest, sendSettlementInput](./resignation-settlement-documents/us-005.api.md) | [P-OFB-03/10](./resignation-settlement-documents/us-005.fe.md) |

Dùng chung từ Onboarding: [ENT-TKT-001 ExecutionTicket](../../../onboarding/docs/specs/assignment-and-execution-tickets/us-002.entity.md), [completeTicket](../../../onboarding/docs/specs/assignment-and-execution-tickets/us-002.api.md), [Sổ cấp phát](../../../onboarding/docs/specs/assignment-and-execution-tickets/us-002.ff.md).

Chưa viết: exit interview (US-OFB-12, P3); đề xuất nghỉ do quản lý tạo (D-OFB-01); form thanh toán phép gọi Payroll API (D-OFB-05, F-OFB-22); trợ lý hướng dẫn (US-OFB-17, Q-27). Spec sprint 8 ([đặc tả sprint 8](./resignation-settlement-documents/us-005.ff.md)) chờ quyết định D-OFB-03 và D-OFB-05 (xem [FF mục 23](./resignation-settlement-documents/us-005.ff.md#23-partner--stakeholder-notes)).

## Quy ước

| Mục | Quy ước |
|---|---|
| Thư mục | Mỗi chức năng một thư mục, tên tiếng Anh kebab-case (ví dụ `handover/`); sprint ghi trong bảng trên |
| Tên file | `us-NNN.{ff,entity,api,fe}.md` trong thư mục. `NNN` trùng số thứ tự feature (FEAT-OFB-NNN) |
| ID | `FEAT-OFB-NNN`, `ENT-OFB-NNN` |
| Mã lỗi | Chỉ dùng mã trong [api/README](../api/README.md) |
