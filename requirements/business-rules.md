# Business rules — Onboarding, Offboarding, Documents

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.1 · 17/11/2026

[← Back to README](../README.md)

Codes `BR-01…BR-13` belong to the ticket spec and UC-08 and are not redefined here. The legal basis is a summary by the BA and **needs confirmation from Legal** (Q-14). Figures marked "configurable" are parameters; HR sets the values.

## 1. Onboarding

| ID | Rule | Basis / reason |
|---|---|---|
| BR-ONB-01 | Each new hire has exactly one open onboarding case. A case cannot be finalized without the start date, position, department, and direct manager | Operations |
| BR-ONB-02 | The checklist is generated from the template in effect on the creation date. A template change does not affect running cases | Operations |
| BR-ONB-03 | Task due dates are calculated in working days relative to D0. When D0 changes, every due date that is not completed moves with it and the parties are notified | Operations |
| BR-ONB-04 | A required task can move to "Not applicable" only when HR records a reason | Control |
| BR-ONB-05 | An equipment ticket becomes "Completed" only when all result fields are entered; the result is recorded in the Asset ledger | Supports recovery at offboarding |
| BR-ONB-06 | A case is "Ready for day one" when every task in the D-1 condition list is completed ([checklist section 7](../onboarding/02-checklist-catalog.md)) | Goal G1 |
| BR-ONB-07 | Overdue task: remind the holder after 24 hours, notify the department lead after 48 hours. With fewer than 2 working days before D0, notify HR at once (configurable) | Aligned with the ticket platform |
| BR-ONB-08 | The probation contract / labor contract must be signed before the employee starts work. The system warns when D0 arrives and no signature is recorded | Labor Code 2019 Art. 13, 14 |
| BR-ONB-09 | The probation period does not exceed the maximum for the type of work: 180 days (enterprise managers), 60 days (college degree or higher required), 30 days (intermediate level, technical workers, professional staff), 6 working days (other work). Remind about the assessment before the deadline | Labor Code 2019 Art. 25 |
| BR-ONB-10 | Emails and notifications are sent only when HR presses send. The system fills in the data from the case | AI-1 |
| BR-ONB-11 | Access is granted by the permission group of the position. Access outside the group needs a manager request and consent from the system owner | Least privilege |
| BR-ONB-12 | Canceling onboarding: close every open ticket; each item already provided creates a recovery ticket. The case becomes "Canceled" only when the recovery tickets are done | Asset and access control |
| BR-ONB-13 | The quiz has a pass threshold (configurable). A failed quiz can be retaken; past the allowed number of attempts, HR and the manager are notified | Integration training |
| BR-ONB-14 | A case closes only when every required task is done, no required document is missing, and the probation assessment reminder is created | Operations |

## 2. Documents, OCR, AI check

| ID | Rule | Basis / reason |
|---|---|---|
| BR-DOC-01 | The employee must consent to personal data processing, including the use of OCR/AI, before uploading documents. The consent record is stored | Personal Data Protection Law 91/2025/QH15; Decree 356/2025/NĐ-CP |
| BR-DOC-02 | Fields with confidence below the threshold are **not filled in automatically**; a person handles them | Meeting 15/11 section 5 |
| BR-DOC-03 | Identity fields (Citizen ID number, full name, date of birth, account number, tax code, social insurance code) always need HR Admin confirmation, even with high confidence | Risk R2 |
| BR-DOC-04 | A case becomes "Accepted" only when no "Mismatch" flag is left unhandled. Handling a flag requires recording the resolution | Control |
| BR-DOC-05 | Only the HR Admin marks a document as valid and "Original verified". AI does not have this permission | AI-1 |
| BR-DOC-06 | The company does not keep originals of employees’ identity papers, degrees, or certificates. After verification, record "Original returned" | Labor Code 2019 Art. 17 |
| BR-DOC-07 | A document that may be submitted later must have a deadline (configurable, proposed 30 days). When it is overdue, remind the employee and notify HR | Operations |
| BR-DOC-08 | AI does not use the word "forged". Unusual signs are shown as "Original needs checking"; the conclusion belongs to HR / Legal | Fairness, legal |
| BR-DOC-09 | Health data: only the fit/unfit for work conclusion is stored. Medical details are not sent to AI | AI-5; sensitive data |
| BR-DOC-10 | Every change to case information after acceptance needs supporting documents and HR Admin approval; the old value is kept | Mindmap: "Check information changes" |
| BR-DOC-11 | Store both the initial OCR value and the final value after a person edits it | Measures G3, audit |
| BR-DOC-12 | Documents of candidates who do not take the job are deleted or kept for the prescribed period and are not used for other purposes | Law 91/2025/QH15 (Q-07) |

## 3. Offboarding

| ID | Rule | Basis / reason |
|---|---|---|
| BR-OFB-01 | The earliest LWD is based on the notice period: 45 days (indefinite-term contract), 30 days (fixed-term contract of 12–36 months), 3 working days (contract under 12 months). An earlier date needs an agreement between both sides. Special occupations follow their own rules | Labor Code 2019 Art. 35 |
| BR-OFB-02 | During probation, either side can cancel the agreement without notice | Labor Code 2019 Art. 27 |
| BR-OFB-03 | Nobody approves their own resignation request | BR-01 |
| BR-OFB-04 | An employee can withdraw the request before the LWD if the company agrees. A withdrawal cancels the case and closes the recovery tickets | Labor Code 2019 Art. 38 |
| BR-OFB-05 | The recovery list comes from the Asset ledger. Items added by hand must record who added them | Control |
| BR-OFB-06 | Access is revoked no later than the end of the LWD. For immediate leaving, access is revoked at once. If access is still open after the LWD, HR and IT are alerted | Information security |
| BR-OFB-07 | Keeping or forwarding email after the LWD needs a manager request, has a time limit, and is logged | Information security |
| BR-OFB-08 | Clearance without an answer by the deadline is escalated and **never** defaults to "none outstanding" | Control |
| BR-OFB-09 | Deductions in the settlement need evidence (receipts, policy, signed commitment) and the employee can view them. Disputed items are separated | Labor Code 2019 Art. 102, 129 |
| BR-OFB-10 | Pay all amounts in full within 14 working days from the contract termination date (in special cases no more than 30 days). The system counts the deadline and raises alerts | Labor Code 2019 Art. 48 |
| BR-OFB-11 | The company completes the confirmation of social and unemployment insurance periods and returns it with other original documents it holds | Labor Code 2019 Art. 48 |
| BR-OFB-12 | Unused annual leave is paid at termination. The number of days is calculated by code | Labor Code 2019 Art. 113 |
| BR-OFB-13 | Settlement figures are calculated by code / Payroll. AI only explains | AI-2 |
| BR-OFB-14 | Missing or damaged assets: record the condition; compensation follows the policy and is determined by Accounting and the authorized person. The system does not calculate it | Labor Code 2019 Art. 129 |
| BR-OFB-15 | A case becomes "Closed" only when the manager confirmed the handover, every recovery ticket is done or recorded as outstanding, clearance is complete, the settlement inputs are transferred, and the documents are issued. Otherwise it can only be "Closed with open items" with a follow-up owner | Operations |
| BR-OFB-16 | Exit interview reports show aggregates only; groups under 5 people are not shown separately (configurable). The direct manager cannot see the interview of their own employee | Confidentiality, honest feedback |

## 4. Shared

| ID | Rule | Basis / reason |
|---|---|---|
| BR-COM-01 | AI-1…AI-5 of the ticket spec apply to the whole cluster | Ticket spec v2.0 |
| BR-COM-02 | All AI-generated content has the label "AI suggestion", has Apply / Dismiss buttons, and is logged | AI-4; CLAUDE.md |
| BR-COM-03 | Every action on cases, documents, and the Asset ledger is written to the audit log: who, what, when | Supports Inspection (M4) |
| BR-COM-04 | There is no assistant chat. Every action goes through forms and business screens | Meeting 15/11 section 2 |
