HRM · Module Offboarding (prototype)
=====================================

Open index.html in a browser. Choose a role in the right corner; each role has its own screen tabs.

Files
- index.html     Module frame: role dropdown, screen tabs by role.
- hr.html        HR: case list by LWD, editor (prep checklist, step stepper, expected results, ticket drawer, case closure).
- employee.html  Leaver portal, with the offboarding assistant.
- handover.html  Receive handover screen for the recipient, with the handover assistant.
- tracker.html   Shared progress by role (HR, leaver, recipient, manager, IT, Administration, Accounting, C&B).

Notes
- Sample data, no backend. Demo clock: HR 17/11/2026 16:40, shared progress 18/11/2026 10:00.
- Time statuses (On time, Due soon, Overdue, Done late) are calculated by code.
  The threshold for "Due soon" is a proposed value, waiting to be settled.
- The 7 offboarding design decisions are not applied yet (leaving proposal ticket, signed hard copy,
  handover content confidentiality, payroll API, evidence from both sides, ...) because 8 questions are still open.
- All files must be in the same folder.
