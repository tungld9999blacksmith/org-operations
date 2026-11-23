# AI Agent Specification — Agent trong việc checklist

## 1. Document Information

| Field | Value |
| --- | --- |
| Agent ID | `AGT-ONB-001` |
| Feature | F-ONB-26 Agent trong việc checklist |
| User Story | US-ONB-33 (AC-UC-ONB-13) |
| Sprint | 4 |
| Status | `Draft` — phụ thuộc Q-27 (giữ hay bỏ chat), BR-COM-04 |
| Related API | `requestAiSuggestion`, `applyAiSuggestion` ([openapi.yaml](../api/openapi.yaml)) |
| Related NFR | NFR-AI-01, 02, 05, 06 |
| Last Updated | `2026-11-22` |

---

# 2. Purpose

Giúp HR chuẩn bị nhanh một việc trong checklist chuẩn bị: soạn mô tả, tóm tắt, tách việc nhỏ, soạn email. Agent **chỉ gợi ý**; không tự ghi dữ liệu, không gửi email.

---

# 3. Scope

## 3.1 In Scope

| Lệnh | `feature` | Đầu vào | Đầu ra |
|---|---|---|---|
| `/soan` | `prepTaskDraft` | Tiêu đề việc, chặng, D0 | Mô tả việc (≤ 120 từ) |
| `/tomtat` | `prepTaskSummary` | Mô tả + ghi chú của việc | 3–5 gạch đầu dòng |
| `/viecnho` | `prepTaskSplit` | Việc + hạn | Danh sách việc nhỏ kèm `dayOffset` đề xuất |
| `/email` | `prepTaskEmail` | Việc + người nhận (vai trò) | Tiêu đề + thân email |

## 3.2 Out of Scope

- Chat tự do, hỏi đáp chính sách (Q-27).
- Gọi API ghi dữ liệu, gửi email.
- Đọc hồ sơ cá nhân người mới (CCCD, ngân hàng, sức khoẻ).

---

# 4. Actors & Permissions

| Actor | Can |
|---|---|
| `ONB_HR`, `ONB_HR_ADMIN` | Gọi lệnh trên việc thuộc process có quyền; áp dụng gợi ý |
| Agent | Chạy với quyền của người gọi (NFR-AI-06); không có tài khoản riêng |

---

# 5. Interaction Flow

```mermaid
sequenceDiagram
    actor HR
    participant UI as PrepTask panel
    participant API as AiEndpoints
    participant H as RequestAiSuggestionHandler
    participant M as IDataMasker
    participant LLM as ILlmClient
    participant DB as ai_suggestion
    HR->>UI: /viecnho
    UI->>API: POST /ai/suggestions {feature, targetRef}
    API->>H: RequestAiSuggestionQuery
    H->>H: Kiểm quyền trên targetRef
    H->>M: Mask(context)
    alt không che được
        M-->>H: Blocked
        H-->>UI: 422 VALIDATION_FAILED (không gửi AI)
    else
        H->>LLM: prompt template + context đã che
        LLM-->>H: output
        H->>DB: lưu PENDING + log
        H-->>UI: AiSuggestion
    end
    HR->>UI: Áp dụng
    UI->>API: POST /ai/suggestions/{id}/apply
    API-->>UI: APPLIED, UI gọi API nghiệp vụ tương ứng
```

---

# 6. Context Building

| `feature` | Context gửi model |
|---|---|
| tất cả | Tên process, loại, D0 (ngày), tên chặng, tiêu đề + mô tả việc |
| `prepTaskEmail` | Thêm vai trò người nhận (IT, Hành chính…), không thêm email/điện thoại |
| `prepTaskSplit` | Thêm số ngày làm việc còn lại tới hạn |

`targetRef` dạng `prepTask:{id}`.

---

# 7. Prompt Template

Lưu ở `Modules/Assistant/Infrastructure/Prompts/{feature}.md`, có phiên bản (`prompt_version`). Cấu trúc:

```text
[Hệ thống] Bạn hỗ trợ HR chuẩn bị onboarding. Tiếng Việt, ngắn, không bịa số liệu, không đưa thông tin cá nhân.
[Nhiệm vụ] {mô tả theo feature}
[Định dạng] {JSON schema đầu ra}
[Ngữ cảnh] {context đã che}
```

Đầu ra `prepTaskSplit` là JSON `[{ "title": string, "dayOffset": int }]`; không parse được → lỗi `INTERNAL_SERVER_ERROR` và log.

---

# 8. Masking (NFR-AI-02)

- `IDataMasker` thay tên người bằng `[NGƯỜI_1]…`, bỏ số CCCD, số tài khoản, email, điện thoại bằng regex + danh sách trường.
- Phát hiện từ khoá sức khoẻ, CCCD còn sót → chặn, không gửi.
- Tên được khôi phục trong `output` phía server trước khi trả UI.

---

# 9. Human-in-the-loop

- Gợi ý luôn mang nhãn "Gợi ý của AI" (`label`).
- "Áp dụng" chỉ đánh dấu `APPLIED`; UI điền vào form, người dùng vẫn bấm Lưu → API nghiệp vụ (`updatePrepTask`, `createPrepTask`).
- "Bỏ qua" → `DISMISSED` (gọi apply với trạng thái bỏ qua — hoặc không gọi, hết hạn sau 7 ngày).

---

# 10. Logging & Audit (NFR-AI-01)

Bảng `ai_suggestion`: `feature`, `target_ref`, `model`, `model_version`, `prompt_version`, `masked_input`, `output`, `status`, `requested_by`, `requested_at`, `applied_at`, `latency_ms`, `tokens_in`, `tokens_out`.

---

# 11. Failure & Fallback (NFR-AI-05)

| Case | Behavior |
|---|---|
| Model lỗi / > 20 s | `503`-like ProblemDetails `INTERNAL_SERVER_ERROR`; UI: "Trợ lý tạm không dùng được" — form vẫn nhập tay |
| Hết hạn mức | Cùng như trên, log cảnh báo |
| Không che được | `422 VALIDATION_FAILED`, violation `AI_MASKING_BLOCKED` |

---

# 12. Configuration

`Ai:Provider`, `Ai:Model`, `Ai:TimeoutSeconds=20`, `Ai:Enabled` (tắt → UI ẩn lệnh). Khoá API ở secret store (ADR-015). Nhà cung cấp chưa chốt — xem §15.

---

# 13. Evaluation

- Bộ mẫu 20 việc chuẩn bị thật (đã che) × 4 lệnh; HR chấm Dùng được / Sửa nhẹ / Không dùng.
- Mục tiêu: ≥ 70% "Dùng được" hoặc "Sửa nhẹ" trước khi bật cho người dùng.
- Test masking: bộ mẫu có CCCD, sức khoẻ — 100% bị chặn hoặc che (AI-ONB-002).

---

# 14. Acceptance Criteria

- **AC-01** `/viecnho` trả danh sách việc nhỏ; Áp dụng điền vào form, chưa lưu cho tới khi bấm Lưu.
- **AC-02** Mọi lần gọi có dòng `ai_suggestion` với input đã che.
- **AC-03** Tắt `Ai:Enabled` → không có lệnh trên UI; các luồng khác không đổi.
- **AC-04** Người không có quyền trên process gọi → `404 RESOURCE_NOT_FOUND`.

---

# 15. Open Questions

| ID | Question |
|---|---|
| Q-27 | Giữ trợ lý chat cột phải? Spec này chỉ gồm 4 lệnh có cấu trúc. |
| AGT-ONB-001-Q1 | Nhà cung cấp model (Azure OpenAI trong tenant hay Anthropic qua API) và nơi lưu dữ liệu. |

---

# 16. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | Bản đầu |
