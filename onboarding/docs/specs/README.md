# Specs — Onboarding

Spec chi tiết cho các increment ở [09-step-7-readiness](../09-step-7-readiness.md). Mỗi feature có 4 file: chức năng (ff), entity, API, frontend. Viết spec trước khi bắt đầu sprint tương ứng.

## Danh sách

| Sprint | Feature | FF | Entity | API | FE |
|---|---|---|---|---|---|
| 2 | FEAT-ONB-001 Lập và phát hành process | [ff](./process-setup-and-publish/us-001.ff.md) | [ENT-ONB-001 OnboardingProcess](./process-setup-and-publish/us-001.entity.md) | [publishProcess](./process-setup-and-publish/us-001.api.md) | [P-ONB-03](./process-setup-and-publish/us-001.fe.md) |
| 3 | FEAT-ONB-002 Chỉ định phụ trách, ticket thực hiện | [ff](./assignment-and-execution-tickets/us-002.ff.md) | [ENT-TKT-001 ExecutionTicket](./assignment-and-execution-tickets/us-002.entity.md) | [completeTicket](./assignment-and-execution-tickets/us-002.api.md) | [P-ONB-09/10](./assignment-and-execution-tickets/us-002.fe.md) |
| 4 | FEAT-ONB-003 Bảng sẵn sàng D-1, nhắc và leo thang, thư | [ff](./readiness-tracking-reminders-mail/us-003.ff.md) | [ENT-ONB-003 OnboardingMail + ReminderLog](./readiness-tracking-reminders-mail/us-003.entity.md) | [getReadinessBoard, sendMail](./readiness-tracking-reminders-mail/us-003.api.md) | [P-ONB-01/02/04](./readiness-tracking-reminders-mail/us-003.fe.md) |
| 4 | AGT-ONB-001 Agent trong việc checklist | — | — | — | [agent](./checklist-ai-agent/us-005.agent.md) |
| 7 | FEAT-ONB-004 Cổng người mới, nộp và kiểm tra giấy tờ (P2) | [ff](./new-hire-portal-documents/us-004.ff.md) | [ENT-ONB-004 OnboardingDocument](./new-hire-portal-documents/us-004.entity.md) | [uploadDocument, acceptDocument](./new-hire-portal-documents/us-004.api.md) | [P-ONB-05/06, 12/13](./new-hire-portal-documents/us-004.fe.md) |

Chưa viết: Sprint 7 phần hỏi đáp và import người mới (US-ONB-19, 32 — chờ Q-02, Q-15, Q-27); P3 (kế hoạch hội nhập, đào tạo, bài thu hoạch). Mỗi API còn lại chỉ cần spec riêng khi có quy tắc nghiệp vụ không nằm hết trong [openapi.yaml](../api/openapi.yaml) và [06-acceptance-criteria](../06-acceptance-criteria.md).

Trạng thái: spec sprint 2–3 viết theo dạng rút gọn; spec sprint 4 và 7 bám [bộ template](../../../../docs-templates/templates/specs/) đầy đủ mục hơn. Khi cập nhật spec cũ, chuyển dần sang dạng template.

## Quy ước

| Mục | Quy ước |
|---|---|
| Thư mục | Mỗi chức năng một thư mục, tên tiếng Anh kebab-case (ví dụ `readiness-tracking-reminders-mail/`); sprint ghi trong bảng trên |
| Tên file | `us-NNN.{ff,entity,api,fe}.md` trong thư mục; `us-NNN.agent.md` cho AI agent. `NNN` trùng số thứ tự feature (FEAT-ONB-NNN; agent là 005) |
| ID | `FEAT-ONB-NNN`, `ENT-ONB-NNN` / `ENT-TKT-NNN`, `AGT-ONB-NNN` |
| Mã lỗi | Chỉ dùng mã trong [api/README](../api/README.md) |
| Trạng thái | Draft → Reviewed → Approved (bảng Approval cuối file) |
| Nguồn sự thật | Hợp đồng HTTP: `openapi.yaml`; quy tắc: [business-rules](../requirements/business-rules.md); spec giải thích cách làm |
