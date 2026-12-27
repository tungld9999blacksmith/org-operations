# 10. Quality Requirements

Mapped to [QG-1 … QG-5](01-introduction-and-goals.md) and the measurable [NFR baseline](../../requirements/non-functional-requirements.md).

Structure: ID, Quality Attribute, Scenario, Environment, Expected Response, Measurement.

## QR-01 Account still open after the LWD

|                       |         |
| --------------------- | ------- |
| **ID**                | QR-01   |
| **Quality Attribute** | Time correctness, security (QG-1) |
| **Scenario**          | LWD 15/12; the email locking ticket is not done at 00:00 16/12 |
| **Environment**       | Normal operation |
| **Expected Response** | Within ≤ 5 minutes HR and the IT department lead receive an alert; the case shows the account locking step as "Overdue" |
| **Measurement**       | `TIME-OFB-002` (NFR-OFB-01) |

## QR-02 The leaver does not see internal data

|                       |         |
| --------------------- | ------- |
| **ID**                | QR-02   |
| **Quality Attribute** | Privacy (QG-2) |
| **Scenario**          | The leaver opens shared progress just after Accounting recorded an outstanding item and IT wrote in the internal channel |
| **Environment**       | Token of the leaver |
| **Expected Response** | No internal messages; an outstanding item appears only after it is finalized and only the leaver’s own; an overdue IT task is shown as "Behind schedule" |
| **Measurement**       | `SEC-OFB-001` |

## QR-03 A silent clearance never becomes "none outstanding"

|                       |         |
| --------------------- | ------- |
| **ID**                | QR-03   |
| **Quality Attribute** | Correctness (QG-4) |
| **Scenario**          | Accounting does not answer the clearance by LWD-3 |
| **Environment**       | Normal operation |
| **Expected Response** | The clearance keeps `NO_RESPONSE`, escalated; `sendSettlementInput` returns `422 CLEARANCE_INCOMPLETE` |
| **Measurement**       | Test BR-OFB-08 |

## QR-04 An LWD change updates every schedule

|                       |         |
| --------------------- | ------- |
| **ID**                | QR-04   |
| **Quality Attribute** | Consistency (QG-1) |
| **Scenario**          | HR changes the LWD from 15/12 to 20/12 |
| **Environment**       | Running case, 13 steps, 6 tickets |
| **Expected Response** | In one transaction ≤ 3 s: every unfinished due date, locking time, and payment deadline changes; IT is informed |
| **Measurement**       | `PERF-OFB-002` (NFR-OFB-02) |

## QR-05 Handover traceability

|                       |         |
| --------------------- | ------- |
| **ID**                | QR-05   |
| **Quality Attribute** | Auditability (QG-3) |
| **Scenario**          | After 6 months, Inspection asks who accepted the item "Repository payment-api" |
| **Environment**       | Closed case |
| **Expected Response** | The audit shows the sender, the recipient, the confirmation time, and the manager’s completion confirmation |
| **Measurement**       | `AUD-OFB-001` |
