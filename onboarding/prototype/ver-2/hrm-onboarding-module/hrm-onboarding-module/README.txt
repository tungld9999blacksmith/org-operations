HRM · Module Onboarding (prototype)
====================================

Open index.html in a browser. Choose a role in the right corner; each role has its own screen tabs.

Files
- index.html       Module shell: role dropdown, screen tabs per role.
- hr.html          HR: Onboarding processes (list, editor), overview, document check, orientation, templates.
- tracker.html     Shared tracking for all parties (6 stages, shared / internal channel).
- portal.html      New hire portal (next task, to do, submit documents, assistant).
- backoffice.html  Ticket inbox for back-office and supporters (IT, Administration, C&B, L&D).

Roles
- HR Onboarding, HR Admin, New hire, Direct manager, IT, Administration, C&B, L&D.

Notes
- Data is sample data, there is no backend; the demo clock is set to 17/11/2026.
- Time statuses (On time, Due soon, Overdue, Done late) are calculated by code.
  The threshold for "Due soon" uses proposed values: 1 working day for tasks with a due date,
  2 hours for tasks with a specific time (to be confirmed).
- Keep all files in the same folder so that the module shell can embed the screens.
- Each file can be opened on its own; add ?embed=1&role=<role> to hide the header as in the module.
