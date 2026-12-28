# AI Agent Specification — Agent in checklist tasks

## 1. Document Information

| Field | Value |
| --- | --- |
| Agent ID | `AGT-ONB-001` |
| Feature | F-ONB-26 Agent in checklist tasks |
| User Story | US-ONB-33 (AC-UC-ONB-13) |
| Sprint | 4 |
| Status | `Draft` — depends on Q-27 (keep or drop chat), BR-COM-04 |
| Related API | `requestAiSuggestion`, `applyAiSuggestion` ([openapi.yaml](../api/openapi.yaml)) |
| Related NFR | NFR-AI-01, 02, 05, 06 |
| Last Updated | `2026-11-22` |

---

# 2. Purpose

Helps HR prepare a task in the preparation checklist quickly: draft a description, summarize, split into subtasks, draft an email. The agent **only suggests**; it does not write data or send emails.

---

# 3. Scope

## 3.1 In Scope

| Command | `feature` | Input | Output |
|---|---|---|---|
| `/soan` | `prepTaskDraft` | Task title, step, D0 | Task description (≤ 120 words) |
| `/tomtat` | `prepTaskSummary` | Task description + notes | 3–5 bullet points |
| `/viecnho` | `prepTaskSplit` | Task + due date | List of subtasks with `dayOffset` proposes |
| `/email` | `prepTaskEmail` | Task + recipient (role) | Email subject + body |

## 3.2 Out of Scope

- Free chat, policy Q&A (Q-27).
- Calling write APIs, sending emails.
- Reading the new hire’s personal file (Citizen ID, bank, health).

---

# 4. Actors & Permissions

| Actor | Can |
|---|---|
| `ONB_HR`, `ONB_HR_ADMIN` | Runs a command on a task in a process they have access to; applies the suggestion |
| Agent | Runs with the caller’s permissions (NFR-AI-06); has no account of its own |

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
    H->>H: Check permission on targetRef
    H->>M: Mask(context)
    alt cannot be masked
        M-->>H: Blocked
        H-->>UI: 422 VALIDATION_FAILED (not sent to AI)
    else
        H->>LLM: prompt template + masked context
        LLM-->>H: output
        H->>DB: save PENDING + log
        H-->>UI: AiSuggestion
    end
    HR->>UI: Apply
    UI->>API: POST /ai/suggestions/{id}/apply
    API-->>UI: APPLIED, the UI calls the matching business API
```

---

# 6. Context Building

| `feature` | Context sent to the model |
|---|---|
| all | Process name, type, D0 (date), step name, task title + description |
| `prepTaskEmail` | Adds the recipient role (IT, Administration…), never an email/phone number |
| `prepTaskSplit` | Adds the number of working days left until the due date |

`targetRef` in the form `prepTask:{id}`.

---

# 7. Prompt Template

Stored in `Modules/Assistant/Infrastructure/Prompts/{feature}.md`, versioned (`prompt_version`). Structure:

```text
[System] You help HR prepare onboarding. English, short, never invent figures, never include personal information.
[Task] {description by feature}
[Format] {output JSON schema}
[Context] {masked context}
```

The output of `prepTaskSplit` is JSON `[{ "title": string, "dayOffset": int }]`; cannot be parsed → error `INTERNAL_SERVER_ERROR` and log.

---

# 8. Masking (NFR-AI-02)

- `IDataMasker` replaces people names with `[PERSON_1]…`, and removes Citizen ID numbers, account numbers, emails, and phone numbers with regex + a field list.
- Remaining health or Citizen ID keywords detected → block, do not send.
- Names are restored in `output` on the server before the UI receives the result.

---

# 9. Human-in-the-loop

- Suggestions always carry the label "AI suggestion" (`label`).
- "Applies to" only marks `APPLIED`; the UI fills the form and the user still presses Save → business API (`updatePrepTask`, `createPrepTask`).
- "Skipped" → `DISMISSED` (call apply with the dismissed status — or do not call; expires after 7 days).

---

# 10. Logging & Audit (NFR-AI-01)

Table `ai_suggestion`: `feature`, `target_ref`, `model`, `model_version`, `prompt_version`, `masked_input`, `output`, `status`, `requested_by`, `requested_at`, `applied_at`, `latency_ms`, `tokens_in`, `tokens_out`.

---

# 11. Failure & Fallback (NFR-AI-05)

| Case | Behavior |
|---|---|
| Model error / > 20 s | `503`-like ProblemDetails `INTERNAL_SERVER_ERROR`; UI: "The assistant is temporarily unavailable" — the form still accepts manual input |
| Quota used up | Same as above, log a warning |
| Cannot be masked | `422 VALIDATION_FAILED`, violation `AI_MASKING_BLOCKED` |

---

# 12. Configuration

`Ai:Provider`, `Ai:Model`, `Ai:TimeoutSeconds=20`, `Ai:Enabled` (off → the UI hides the commands). API keys are kept in the secret store (ADR-015). The provider is not decided — see §15.

---

# 13. Evaluation

- A set of 20 real preparation tasks (masked) × 4 commands; HR rates them Usable / Minor edits / Not usable.
- Target: ≥ 70% "Usable" or "Minor edits" before it is enabled for users.
- Masking test: samples with Citizen ID and health data — 100% blocked or masked (AI-ONB-002).

---

# 14. Acceptance Criteria

- **AC-01** `/viecnho` returns a list of subtasks; Apply fills the form and nothing is saved until Save is pressed.
- **AC-02** Every call has a row in `ai_suggestion` with the masked input.
- **AC-03** Turn off `Ai:Enabled` → no commands in the UI; the other flows do not change.
- **AC-04** A user without access to the process calls → `404 RESOURCE_NOT_FOUND`.

---

# 15. Open Questions

| ID | Question |
|---|---|
| Q-27 | Keep the chat assistant in the right column? This spec covers only 4 structured commands. |
| AGT-ONB-001-Q1 | Model provider (Azure OpenAI in the tenant or Anthropic through the API) and data residency. |

---

# 16. Change Log

| Version | Date | Change |
|---|---|---|
| v1.0 | 2026-11-22 | First version |
