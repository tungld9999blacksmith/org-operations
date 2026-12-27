# Open questions and assumptions

> Draft 0.1 · 17/11/2026

[← Back to README](README.md)

Level: **Blocking** = must be answered before the PRD is final · **Needed** = answer before detailed design · **Later** = can wait.

## Open questions

| ID | Question | Ask | Level | Working assumption |
|---|---|---|---|---|
| Q-01 | What are the current baseline and target thresholds for G1…G6? | HR | Needed | Use the thresholds proposed in the PRD |
| Q-02 | Where does offer data come from (eHiring or manual entry)? Can it be integrated? | HR, IT | Blocking | V1 uses manual entry or file import |
| Q-03 | Are the milestones in the task catalog (D-7, D-5, D-2…) realistic? What is the minimum number of preparation days? | HR, back office | Needed | As in the proposed catalog |
| Q-04 | Which documents are required, which can be submitted late, and by when? Which originals does the company currently keep? | HR, Legal | Blocking | As in table DOC-01…12 |
| Q-05 | Are online background checks (hostile behavior, past dismissals) in scope? What is the legal basis and how is consent obtained? | Legal, leadership | Blocking | **Not** in V1 |
| Q-06 | What is the OCR confidence threshold? Who fills in the fields below it first, HR Admin or the employee? | HR, engineering | Needed | The employee reviews and corrects first, HR Admin confirms afterwards |
| Q-07 | How long are files kept for candidates who did not join and for former employees? | Legal | Needed | Not set; no automatic deletion in V1 |
| Q-08 | Signing: sign on paper and scan, or use digital signatures? Which provider? | HR, Legal, IT | Needed | V1 tracks the status and stores the scan |
| Q-09 | Does the company already have an asset management system and IAM? Is the Asset ledger the source of truth or a copy? | IT, Administration | Blocking | The Asset ledger is the source of truth in V1 |
| Q-10 | Keep or drop US-04 (AI creates a leave request from a sentence) after the decision "create tickets with a form"? | Tùng | Needed | Drop sentence input, keep AI suggestions in the form |
| Q-11 | Transfer between legal entities in the group: treat as offboarding + onboarding or as a separate transfer flow? | Group HR | Later | Outside V1 |
| Q-12 | Should offboarding record "eligible for rehire" ? Who decides and who can see it? | HR, Legal | Later | Not in V1 |
| Q-13 | Through which channel can former employees report to Inspection? | Inspection | Later | HR receives the report on their behalf |
| Q-14 | Legal to confirm the legal bases in business-rules.md, especially how Luật 91/2025/QH15 (Personal Data Protection Law) applies to citizen ID photos, health certificates and AI processing | Legal | Blocking | — |
| Q-15 | Which OCR service / AI model, and where is the data processed? | Engineering, Information Security | Blocking | Not chosen |
| Q-16 | Which LMS runs the induction training and tests? How does it relate to Training Course Studio? | L&D | Needed | Record results by hand if not integrated |
| Q-17 | What does "Drop departments" mean in the meeting minutes? Does it affect the organization chart used for assignment? | Tùng | Needed | No effect |
| Q-18 | Which departments make up the back office in each subsidiary, and does each have its own queue? | HR, Administration | Needed | IT, Administration, Security/Reception, C&B, Accounting |
| Q-19 | Which department calculates and records compensation for missing/damaged assets, and what are the current rules? | Accounting, HR | Later | The system only records it |
| Q-20 | Scope: one company, or several legal entities and locations from V1? | Leadership | Blocking | One legal entity, several locations |
| Q-21 | Does creating tickets on Teams with a card form contradict the 15/11 meeting decision "do not create tickets by chat" ? | Tùng | Blocking | No: Teams is a form channel with no free chat (BR-TEAMS-10) |
| Q-22 | Does every employee have a Microsoft 365 account and a Teams license? What about workers and site staff? | IT, HR | Blocking | Office staff do; for people without Teams, HR creates the ticket on their behalf + OTP |
| Q-23 | Will IT allow the HRM app to be installed automatically for all employees and grant it Microsoft Graph permissions? | IT, Information Security | Blocking | Yes, through the organization’s app store |
| Q-24 | Is bulk approval allowed on Teams, or only on the web? | Tùng, managers | Needed | Web only; the card has a button that opens the Approval inbox |
| Q-25 | Which ticket types can be created on Teams in V1? | Tùng | Needed | Leave, overtime and attendance explanations on cards; recruitment opens a web tab |
| Q-26 | Use Microsoft’s built-in Approvals app or build our own HRM bot? | Engineering | Needed | Build our own bot: rules and approval flows live in HRM |
| Q-27 | Keep the assistant chat in the process editor (HR) and the Q&A on the new hire portal, given that the 15/11 meeting and BR-COM-04 dropped the assistant chat? | Tùng | Blocking | Keep an internal assistant chat for HR (it only proposes, HR presses Apply); the new hire portal uses a searchable FAQ |
| Q-28 | Where does the supporters’ availability come from (Outlook/Teams or entered in HRM)? | IT, HR | Needed | V1 enters it in HRM; the recipient can still decline |
| Q-29 | Can a new hire mark a result assigned to another party as done (confirm receipt)? Who can reopen a result that is done? | HR | Needed | The new hire can only "confirm receipt", not act for the party in charge; only HR can reopen |

## Working assumptions

1. The ticket platform (approval flow, SLA, audit log) exists before or at the same time as P1.
2. Onboarding and Offboarding share one Case – Template – Task engine.
3. There is no assistant chat; AI lives inside forms and business screens.
4. Calculating salary and allowances and paying social insurance are outside the system; here we only collect the input and track due dates.
5. Documents and file names are in English.
