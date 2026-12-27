# M1 — Onboarding: OCR and AI document check

> Design status: TARGET V1 · Implementation status: NOT STARTED · Draft 0.1 · 17/11/2026

[← Back to README](../README.md) · [Requirements](01-requirements.md) · Feature: F-ONB-06, F-ONB-07 · Rule: `BR-DOC-*` in [business-rules.md](../requirements/business-rules.md)

Source: mind map branch **Procedures** (Data entry and extraction; Comparison and verification), minutes of the meeting of 15/11, section 5.

## 1. Goals

1. The new hire submits documents once and does not retype information.
2. HR Admin reviews only what the system is not sure about and does not enter everything by hand.
3. Detect missing, expired, or mismatched documents early, and paper copies that differ from the digital ones.

The system does **not** conclude that a document is forged. It only names signs that a person must check.

## 2. Document catalog

Proposed catalog; HR and Legal must confirm it (Q-04). "Keep the original: No" by BR-DOC-06.

| ID | Document | Required | May be deferred | Main extracted fields | Keep the original |
|---|---|---|---|---|---|
| DOC-01 | Citizen ID card | Yes | No | Number, full name, date of birth, gender, place of origin, permanent address, issue date, expiry date | No |
| DOC-02 | Personal résumé | Yes | Yes | Full name, date of birth, address, education, work history, relatives | Yes (submitted copy) |
| DOC-03 | Highest degree | Yes | Yes | Full name, date of birth, school, major, grade, graduation year, degree number | No |
| DOC-04 | Certificates required by the position | By position | Yes | Certificate name, issuer, issue date, expiry date | No |
| DOC-05 | Birth certificate | Yes | Yes | Full name, date of birth, place of birth, father, mother | No |
| DOC-06 | Health certificate | Yes | Yes | Examination date, place, conclusion of fitness (medical details are **not** extracted) | Yes (submitted copy) |
| DOC-07 | ID photo | Yes | No | — (size and background check) | — |
| DOC-08 | Social insurance book / number | If available | Yes | Social insurance number, full name | By social insurance rules |
| DOC-09 | Personal tax code | If available | Yes | Tax code | — |
| DOC-10 | Bank account information | Yes | Yes | Account number, bank, account holder | — |
| DOC-11 | Termination decision of the previous employer | By position | Yes | Company, termination date | No |
| DOC-12 | Documents of dependants | If registering a deduction | Yes | Full name, relationship, date of birth, identity number | No |

## 3. Processing flow

```mermaid
flowchart TD
    A["Employee uploads a photo / PDF"] --> B{"Image quality sufficient?"}
    B -- "No" --> A1["Ask for a new photo, give the reason"]
    B -- "Sufficient" --> C["AI classifies the document"]
    C --> D{"The requested type?"}
    D -- "No" --> D1["Ask the employee:<br/>move to the right item?"]
    D -- "Correct" --> E["OCR extracts the fields<br/>+ confidence per field"]
    E --> F{"Confidence ≥ threshold?"}
    F -- "Yes" --> G["Fill in, label 'AI suggestion'"]
    F -- "No" --> H["Leave empty, show the suggestion<br/>+ image area"]
    G --> I["Employee checks, corrects, submits"]
    H --> I
    I --> J["Code: check completeness,<br/>expiry, format, cross-match"]
    J --> K["AI: summarize the points<br/>HR needs to see"]
    K --> L["HR Admin reviews and confirms<br/>each field below the threshold"]
    L --> M{"Accept?"}
    M -- "More information needed" --> A
    M -- "Accepted" --> N["Write to the employee record"]
    N --> O["D0: check the paper copy"]
    O --> P{"Match?"}
    P -- "Match" --> Q["Original verified"]
    P -- "Different" --> R["Scan the paper copy again,<br/>record the difference, HR decides"]
```

## 4. Layers of checks

| # | Check | Done by | Example | Result |
|---|---|---|---|---|
| C1 | Image quality: blur, glare, cut corners, skew | AI | Citizen ID photo without the right corner | Ask for a new photo |
| C2 | Document classification | AI | Driving licence uploaded under Citizen ID | Ask the employee |
| C3 | Field extraction | AI (OCR) | Citizen ID number, date of birth | Value + confidence |
| C4 | Format | Code | Citizen ID number has 12 digits; valid date | Format error |
| C5 | Validity period | Code | Citizen ID expires within 60 days; health certificate older than 6 months | Flag "Expiring/expired" |
| C6 | Completeness | Code | Degree missing, not marked "submit later" | Flag "Missing" |
| C7 | Consistency between documents | Code matches, AI explains | Date of birth on the Citizen ID ≠ on the degree; name with different diacritics | Flag "Mismatch", names both sources |
| C8 | Consistency with recruitment data | Code | School or graduation year differs from the submitted CV | Flag "Differs from the application" |
| C9 | Unusual signs in the photo | AI | Text area in a different font, signs of editing | Flag "Check against the original" — **never** writes "forged" |
| C10 | Compare paper and digital copies | HR Admin; AI helps to compare the new scan | The original has an issue date that differs from the submitted copy | "Verified" or the difference is recorded |
| C11 | Later changes of information | Code + HR | The employee changes the Citizen ID or address | Review before the update, keep the history |

## 5. Confidence thresholds

The thresholds are configuration parameters; values are decided after a trial on real document samples (Q-06).

| Field group | Example | Handling |
|---|---|---|
| **Identity** | Citizen ID number, full name, date of birth, account number, tax code, social insurance number | Even with high confidence, **HR Admin must confirm** (BR-DOC-03) |
| **Ordinary** | Address, school, major, issuer | ≥ threshold: filled in · below the threshold: empty with a suggestion |
| **Free text** | Work history in the personal résumé | Not filled in; stored with the image for reference |

## 6. Screens needed (input for step 2 — IA)

| Screen | User | Main content |
|---|---|---|
| Submit documents | New hire | List of documents, status of each type, upload, view and correct the extracted data |
| Document review | HR Admin | Left: document photo, selected field highlighted · Right: field, value, confidence, Confirm/Edit buttons · Top: flag table |
| Original verification | HR Admin | List of documents to verify on D0, mark each type, record "original returned" |
| Missing documents board | HR | Employees with deferred documents, deadlines, number of reminders |

AI panel theo rule [CLAUDE.md](../CLAUDE.md) mục 7: nền sapphire tint, viền `--hrm-sapphire-stroke`, ghi "Gợi ý của AI", có Áp dụng / Bỏ qua.

## 7. Data and security

- Document photos are stored encrypted; only the employee, HR Admin, and C&B (documents C&B needs) can view them.
- Health certificate: only the examination date, place, and conclusion fit/not fit are extracted. The medical part is not sent to AI (AI-5).
- Audit trail: who uploaded, who viewed, who edited which field, the original OCR value, and the final value.
- Candidate who does not join: data is deleted or kept by the required period (Q-07).
- Details: `NFR-SEC-*`, `NFR-PDP-*`, `NFR-AI-*` in [non-functional-requirements.md](../requirements/non-functional-requirements.md).
