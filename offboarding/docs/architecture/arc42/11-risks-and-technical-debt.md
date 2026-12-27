# 11. Risks and Technical Debt

## 11.1 Architecture Risk

| ID | Risk | Consequence | Direction |
| -- | ---- | ----------- | --------- |
| R-01 | Seven decisions D-OFB-01…07 are not confirmed | Rework of handover, settlement, leaver portal | Confirm before coding the related stories; keep them outside the backlog |
| R-02 | The Payroll API (D-OFB-05) conflicts with NFR-INT-01 | Changes the V1 scope | ADR-011: export interface, V1 uses a file |
| R-03 | The asset ledger is empty for employees who joined before the system | Missed recovery | Declare by hand, record who added it (BR-OFB-05) |
| R-04 | The leaver has no access after the LWD | Does not receive documents or settlement | Temporary account by personal email (NFR-SEC-06) |
| R-05 | Private data leaks through messages or notifications | Violates BR-OFB-16 | Privacy Filter (ADR-010), tests by role |
| R-06 | Depends on the engine and M3 shared with Onboarding | Changes spread to the other module | Shared regression tests (ADR-009) |

| R-08 | One person builds both modules | Offboarding is late if Onboarding takes longer | Reuse the engine, editor, and tracking screen (ADR-009); code only the specific parts (LWD, handover, recovery, clearance) |

## 11.2 Technical Debt

| ID | Debt | Notes |
| -- | ---- | ----- |
| TD-01 | The prototype uses different fake clocks between screens; data is not connected | Demo only |
| TD-02 | The handover screen has links and suggestions from Jira/Teams/Outlook | May conflict with D-OFB-04 |
| TD-03 | No screens for resignation requests, exit interview, settlement, or the offboarding ticket inbox | Target only |

## 11.3 Decision Status

| Topic | Status |
| ----- | ------ |
| Shared engine and asset ledger | Accepted |
| Privacy Filter | Accepted |
| Payroll file / API | Proposed — OPEN |
| Storing handover content | OPEN |
| Due soon threshold; does overdue block closing | OPEN |
