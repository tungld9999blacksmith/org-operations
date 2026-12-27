# 10. Quality Requirements

Mapped to [QG-1 … QG-5](01-introduction-and-goals.md) and the measurable [NFR baseline](../../requirements/non-functional-requirements.md).

Structure: ID, Quality Attribute, Scenario, Environment, Expected Response, Measurement.

## QR-01 An overdue step shows in time

|                       |         |
| --------------------- | ------- |
| **ID**                | QR-01   |
| **Quality Attribute** | Time correctness (QG-1) |
| **Scenario**          | The result "Hand over the laptop" is due at 17:00 and not done; the server clock passes 17:00 |
| **Environment**       | Normal operation |
| **Expected Response** | Within ≤ 1 minute, the API returns `timeStatus = OVERDUE` for the result, the step shows "!", the process increases its count of overdue steps; after 24 hours the holder is reminded |
| **Measurement**       | `TIME-ONB-001` with a fake clock (NFR-TIME-01) |

## QR-02 A person outside the scope cannot see documents

|                       |         |
| --------------------- | ------- |
| **ID**                | QR-02   |
| **Quality Attribute** | Security (QG-2) |
| **Scenario**          | A direct manager calls the API to view the Citizen ID photo of a new hire in the team |
| **Environment**       | Valid token of the manager |
| **Expected Response** | `403`; the attempt is logged |
| **Measurement**       | `SEC-ONB-002` |

## QR-03 Traceability of documents written by AI

|                       |         |
| --------------------- | ------- |
| **ID**                | QR-03   |
| **Quality Attribute** | Auditability (QG-3) |
| **Scenario**          | HR asks AI to summarize a ticket description, edits it, and clicks Create |
| **Environment**       | Normal operation |
| **Expected Response** | The entry in Exported has the creator and the AI flag; the AI log has the model, masked input, and output; the audit records the ticket creation |
| **Measurement**       | `AUD-ONB-002`, `AI-ONB-001` |

## QR-04 AI fails, HR keeps working

|                       |         |
| --------------------- | ------- |
| **ID**                | QR-04   |
| **Quality Attribute** | AI safety, availability (QG-4) |
| **Scenario**          | The OCR service does not respond when a new hire uploads a Citizen ID card |
| **Environment**       | OCR failure |
| **Expected Response** | The file is still stored; the API returns `202`, the fields are empty for manual entry; HR Admin sees "No OCR result yet" |
| **Measurement**       | `AI-ONB-005` |

## QR-05 A new hire submits documents on a phone

|                       |         |
| --------------------- | ------- |
| **ID**                | QR-05   |
| **Quality Attribute** | Usability (QG-5) |
| **Scenario**          | A new hire photographs and uploads 4 documents on a 360 px phone |
| **Environment**       | 4G |
| **Expected Response** | Completed without horizontal scrolling; each document has an OCR result in ≤ 15 seconds or a message about background processing |
| **Measurement**       | `A11Y-ONB-002`, `PERF-ONB-001` |
