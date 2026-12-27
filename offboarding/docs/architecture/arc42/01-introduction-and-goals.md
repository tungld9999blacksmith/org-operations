# 1. Introduction and Goals

Summary; details in [01-scope.md](../../01-scope.md).

## 1.1 Requirements Overview

### Problem

Offboarding currently runs on Excel and email: the LWD is calculated by hand, accounts stay open after the last day, a silent clearance is understood as "none outstanding", handover has no confirmation, and the payment deadline of 14 working days is easily missed.

### Business goal (V1)

- GO1 No access remains after the LWD; GO2 complete recovery according to the asset ledger.
- GO3 Settlement input sent within the legal deadline; GO4 handover confirmed by the manager.
- GO5 Tasks and expected results done on time; overdue marks appear at each step.

### Functional scope (mapped to feature catalog)

| ID | Capability |
| -- | ---------- |
| F-OFB-01 | Resignation request, earliest LWD, approval, withdrawal |
| F-OFB-02, 13, 14, 15 | LWD-based case, steps, assignment, tickets, results, checklist |
| F-OFB-03, 17 | Handover, handover screen |
| F-OFB-04, 05 | Asset recovery, account locking |
| F-OFB-06, 07, 08 | Clearance, settlement input, documents |
| F-OFB-09, 10, 11 | Exit interview, notifications, tracking board |
| F-OFB-16, 18, 19, 20 | Leaver portal, shared progress, time statuses, documents |
| F-OFB-12 | AI support (no calculation, no confirmation) |

### Non-goals (V1)

Payroll, social insurance filing, disciplinary dismissal, automatic account locking, digital signatures; F-OFB-21…23 wait for decisions.

## 1.2 Quality Goals

| ID | Quality Goal | Why it matters |
| -- | ------------ | -------------- |
| QG-1 | On time by LWD and law | A wrong LWD, locking time, or payment deadline creates legal and security risk |
| QG-2 | Security, privacy | Debts, settlement, exit interview, and project content are not exposed to people without permission |
| QG-3 | Traceability | Who confirmed the handover, received the asset, gave clearance, and when |
| QG-4 | No false sense of safety | Clearance and account locking are never assumed to be done |
| QG-5 | Easy to use for the leaver and the recipient | The leaver knows their tasks, the recipient knows what to receive |

## 1.3 Stakeholders

| Stakeholder | Concerns |
| ----------- | -------- |
| HR / HRBP (`OFB_HR`) | Correct LWD, no late deadlines, cleanly closed cases |
| Leaver (`LEAVER`) | Know what to do, receive full settlement and documents |
| Manager (`LINE_MANAGER`), Approver | Complete handover, no work without an owner |
| Recipient (`HANDOVER_RECEIVER`) | Receive everything, have system access at the right time |
| C&B, Accounting | Figures with a basis, no losses |
| IT, Security | Lock on time, miss no access |
| Legal | Notice period, payment, original documents |
