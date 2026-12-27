# M1 — Onboarding: checklist catalog by party

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.1 · 17/11/2026

[← Back to README](../README.md) · [Requirements](01-requirements.md)

This is the **proposed base template**. HR adjusts it by position, department, and location (F-ONB-01). Deadlines are relative to the start date **D0**; D-5 is 5 working days before D0. The deadlines are proposals that HR must confirm (Q-03).

Legend: **BB** = required · **TC** = optional · **Ticket** = generates an execution ticket to the party in charge.

## 1. HR Onboarding

| ID | Task | Deadline | Type | Output |
|---|---|---|---|---|
| HR-01 | Create and finalize the onboarding case | As soon as the offer is accepted | BB | Checklist, tickets issued |
| HR-02 | Send the welcome letter and onboarding information (date and time, location, welcoming person, documents to prepare, portal link) | D-7 | BB | Letter sent |
| HR-03 | Confirm the start date with the new hire again | D-3 | BB | Confirmation |
| HR-04 | Send the day-one reminder: parking, dress code, day-one schedule | D-1 | BB | Letter sent |
| HR-05 | Announce the new hire to the department and the parties involved | D-1 | BB | Announcement |
| HR-06 | Welcome the employee, hand over the badge, show the seat, parking, and shared areas | D0 | BB | Confirmation |
| HR-07 | Run the orientation: company, culture, organization chart, general policies, which department helps with what | D0 – D+2 | BB | Attendance |
| HR-08 | Guide the signing of papers: probation/labor contract, confidentiality commitment, internal rules | D0 | BB | Signed copies |
| HR-09 | Take the employee to the right department and hand over to the manager | D0 | BB | Confirmation by the manager |
| HR-10 | Run the integration training (with L&D) | D+1 – D+7 | BB | Attendance, test results |
| HR-11 | Check missing documents, remind | D+7, D+30 | BB | Complete case |
| HR-12 | Check in with the new hire | D+7, D+30 | TC | Notes |
| HR-13 | Close the case, create the probation review reminder | 10 days before the end of probation | BB | Case closed |

## 2. HR Admin and C&B

| ID | Task | Party | Deadline | Type | Output |
|---|---|---|---|---|---|
| AD-01 | Review the OCR results, confirm the data of the digital copies | HR Admin | D-2 | BB | Case "Accepted" |
| AD-02 | Compare paper and digital copies, return originals | HR Admin | D0 | BB | "Original verified" |
| AD-03 | Create the employee record, issue the employee code | HR Admin | D-3 | BB | Employee code |
| CB-01 | Prepare the probation / labor contract | C&B | D-2 | BB · Ticket | Contract |
| CB-02 | Collect the tax code, dependants, and salary account | C&B | D+7 | BB · Ticket | C&B data |
| CB-03 | Register for social, health, and unemployment insurance | C&B | By the statutory deadline | BB · Ticket | Confirmation |
| CB-04 | Add the employee to the timesheet and payroll periods | C&B | D0 | BB · Ticket | Confirmation |

## 3. Back-office

| ID | Task | Party | Deadline | Type | Output (written to the Asset ledger) |
|---|---|---|---|---|---|
| IT-01 | Prepare work equipment by the position configuration | IT | D-2 | BB · Ticket | Asset code |
| IT-02 | Create the account, email, and permission groups by position | IT | D-1 | BB · Ticket | Account name, permission groups |
| IT-03 | Install software, issue licences by position | IT | D-1 | TC · Ticket | List of licences |
| IT-04 | Hand over equipment, explain security, change the first password | IT | D0 | BB · Ticket | Handover minutes |
| HC-01 | Arrange the seat | Administration | D-2 | BB · Ticket | Seat position |
| HC-02 | Make the employee badge and access card | Administration | D-1 | BB · Ticket | Badge number |
| HC-03 | Issue the uniform (size declared by the employee on the portal) | Administration | D0 | TC · Ticket | Quantity, size |
| HC-04 | Register the parking pass / parking place | Administration | D-1 | TC · Ticket | Pass number, licence plate |
| HC-05 | Issue stationery and a personal locker | Administration | D0 | TC · Ticket | List |
| AN-01 | Register building access, inform reception for day one | Security / Reception | D-1 | BB · Ticket | Confirmation |

## 4. Direct manager and buddy

| ID | Task | Party | Deadline | Type | Output |
|---|---|---|---|---|---|
| QL-01 | Choose a buddy | Manager | D-5 | BB | Name of the buddy |
| QL-02 | Confirm the equipment, software, and access needed for the position | Manager | D-5 | BB | Input for IT-01…03 |
| QL-03 | Create the integration plan: onboarding documents, 30-60-90 plan, first-week schedule | Manager | D-1 | BB | Plan |
| QL-04 | Introduce the new hire to the team | Manager | D0 | BB | Confirmation |
| QL-05 | Session on department policies and ways of working | Manager | D0 – D+3 | BB | Confirmation |
| QL-06 | Assign the first work, explain the probation goals | Manager | D+1 – D+5 | BB | Probation goals |
| QL-07 | 1-1 check-in | Manager | D+7, D+30, D+60 | BB | Notes |
| BD-01 | Show around, introduce contacts and work tools | Buddy | D0 – D+5 | BB | Confirmation |
| BD-02 | Daily support, feedback to the manager | Buddy | D+1 – D+30 | TC | Notes |

## 5. New hire

| ID | Task | Deadline | Type | Output |
|---|---|---|---|---|
| NV-01 | Consent to the processing of personal data for HR purposes | Before submitting documents | BB | Consent record |
| NV-02 | Submit digital copies of personal documents (list in [03-ocr-ai-check.md](03-ocr-ai-check.md) section 2) | D-3 | BB | Documents "Submitted" |
| NV-03 | Enter additional information: emergency contact, uniform size, licence plate, bank account | D-3 | BB | Data |
| NV-04 | Bring paper copies for verification | D0 | BB | "Original verified" |
| NV-05 | Sign the contract, confidentiality commitment, internal rules, and terms | D0 | BB | Signed copies |
| NV-06 | Read and confirm policies and internal rules | D+3 | BB | Confirmation per document |
| NV-07 | Attend the orientation on time | By schedule | BB | Attendance |
| NV-08 | Attend the integration training | By schedule | BB | Attendance |
| NV-09 | Complete the quizzes and tests | 3 days after each session | BB | Passing result |
| NV-10 | Receive equipment, sign the handover minutes | D0 | BB | Minutes |
| NV-11 | Submit deferred documents | By the deadline of each document | BB | Complete case |

## 6. L&D

| ID | Task | Deadline | Type | Output |
|---|---|---|---|---|
| LD-01 | Schedule the integration training by batch of new hires | D-3 | BB | Schedule |
| LD-02 | Assign the integration course and test on the LMS | D0 | BB | Course assigned |
| LD-03 | Record results, report failures to HR | D+10 | BB | Results |

## 7. Conditions for "Ready for day one" (checked at D-1)

A case becomes **Ready for day one** when these tasks are done: HR-02, HR-03, AD-01, AD-03, CB-01, IT-01, IT-02, HC-01, HC-02, AN-01, QL-01, QL-03, NV-02. If one is missing, the case shows **Not ready** with the name of the person holding it (BR-ONB-06).
