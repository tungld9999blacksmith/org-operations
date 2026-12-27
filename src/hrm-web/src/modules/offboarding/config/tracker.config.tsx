import { RefreshCw } from "lucide-react"

import { StatusBadge } from "@/shared/components/status-badge"
import type { TrackerConfig } from "@/shared/journey-tracker/types"
import { OFB_PEOPLE, ofbTrackMessages, ofbTrackTasks } from "@/modules/offboarding/mocks/tracker.data"
import { OFB_TRACK_CLOCK } from "@/config/demo-clock.config"

/** Configuration of the shared offboarding progress screen (P-OFB-08) for case OFB-2612-001. Sensitive tasks and messages are for priv roles only (BR-OFB-12). */
export const ofbTrackerConfig: TrackerConfig = {
  id: "Offboarding › Shared progress · OFB-2612-001",
  subject: "nv",
  hr: "hr",
  clock: OFB_TRACK_CLOCK,
  logDay: "18/11/2026",
  logStartMinutes: 10 * 60 + 5,
  P: OFB_PEOPLE,
  ROLE: {
    hr: { ch: ["chung", "noibo"], priv: true },
    nv: { ch: ["chung"], priv: true },
    nb: { ch: ["chung"], priv: false },
    ql: { ch: ["chung", "noibo"], priv: false },
    it: { ch: ["noibo", "chung"], priv: false },
    hc: { ch: ["noibo", "chung"], priv: false },
    kt: { ch: ["noibo", "chung"], priv: true },
    cb: { ch: ["noibo", "chung"], priv: true },
  },
  phases: [
    { k: 0, name: "Setup", date: "30/10 – 05/11" },
    { k: 1, name: "Work handover", date: "06/11 – 14/12" },
    { k: 2, name: "Clearance, exit interview", date: "until 11/12" },
    { k: 3, name: "Last working day", date: "Tuesday 15/12" },
    { k: 4, name: "Final settlement, documents", date: "16/12 – 04/01/2027" },
    { k: 5, name: "Close case", date: "04/01/2027" },
  ],
  tasks: ofbTrackTasks,
  messages: ofbTrackMessages,
  seen: { chung: 5, noibo: 2 },
  pin: () => ({
    lwd: "Tuesday 15/12/2026",
    dev: "10:00 · IT Department, floor 5",
    hc: "11:00 · Administration, floor 1",
    sign: "15:00 · Human Resources, floor 4",
    lock: "17:30 · email forwarded to the manager for 30 days",
    contact: "Mai Phương (HRBP) · 0912 345 678",
    ver: "1",
    upd: "17/11/2026 16:40",
    ack: "",
  }),
  pinTitle: "Key information · last working day",
  pinFields: [
    { key: "lwd", label: "Last day", strong: true, required: true },
    { key: "dev", label: "Return devices", required: true },
    { key: "hc", label: "Return badge, items" },
    { key: "sign", label: "Sign documents", required: true },
    { key: "lock", label: "Lock accounts" },
    { key: "contact", label: "Contact" },
  ],
  pinNote: "If the LWD changes, the recovery schedule and account lock time change with it.",
  pinPhase: 3,
  title: (me) => (me ? "Your offboarding progress" : "Offboarding progress · Lê Văn Đức"),
  description: (me) =>
    me
      ? "Follow your tasks and what the departments are doing for you. If you have questions, post them in Discussion."
      : "OFB-2612-001 · Employee resignation · Software Engineer · Software Development · Manager Trần Thị Bình · Recipient Lê Minh Châu",
  status: <StatusBadge tone="processing" icon={RefreshCw}>Running</StatusBadge>,
  tag: (pin) => `LWD ${pin.lwd}`,
  groupOf: (o) => (["it", "hc"].includes(o) ? "IT, Administration" : ["hr", "cb"].includes(o) ? "Human Resources, C&B" : o === "nv" ? "Leaver" : o === "nb" ? "Handover recipient" : o === "kt" ? "Accounting" : o === "ld" ? "L&D" : "Manager"),
  othersHeading: "Departments in progress",
  othersWho: (p) => `${p.role} in charge`,
  subjectDoingLabel: "In progress",
  readyText: "done",
  actions: (t) => (t.own === "nv" && t.ph === 3 ? { update: false, doneLabel: "Mark as done" } : { update: true, doneLabel: t.code === "KT-01" ? "Confirm" : "Complete" }),
  results: {
    "KT-01": { kind: "clearance", label: "Item and evidence", value: "Advance 3,000,000 VND · TU-1123" },
    "IT-02": { kind: "sel", label: "Condition on return", options: ["Good, all accessories included", "Damaged, forwarded to Accounting", "Missing, forwarded to Accounting"] },
    "HC-01": { kind: "txt", label: "Recovered", value: "Badge NV-2019-0331, parking pass 29B1-123.45, 2 shirts, locker 14" },
    "IT-03": { kind: "txt", label: "Lock time, forwarding", value: "Lock at 17:30 on 15/12; forward until 14/01/2027" },
    "CB-01": { kind: "txt", label: "Decision number", value: "QD-NS-2026-1215" },
    "IT-01": { kind: "txt", label: "Transferred", value: "maintainer payment-api, crm-sync; Vault ci-bot" },
    "CB-03": { kind: "txt", label: "Payment date" },
  },
  updateDefault: { "IT-00": "GitLab and Vault are reviewed; Jira and Confluence remain. Expected to finish at 16:00 today.", "NV-02": "Sent 3/8 items; writing the description of the crm-sync repository." },
  chNote: {
    chung: "Shared channel: visible to the leaver, handover recipients, HR, the manager and the departments.",
    noibo: "Internal channel: HR, the manager and the departments. The leaver and recipients cannot see it. Messages about debts are visible only to HR, C&B and Accounting.",
  },
  placeholder: {
    chung: "Enter a message. Everyone, including the leaver, will see it.",
    noibo: "Enter a message. Type @name to mention someone. The leaver cannot see this channel.",
  },
  privacyNote: "Some tasks about debts, final settlement and the exit interview are visible only to HR, C&B, Accounting and the leaver.",
  aiTip: ({ role, unansweredCount }) => {
    if (role === "hr")
      return {
        text: `2 tasks may delay the handover: IT-00 is 1 day late (review of access outside the asset ledger); the item "Internal Q4 report" was returned because data warehouse access is missing. Accounting has recorded 1 outstanding item, with documents due 10/12.${unansweredCount ? " A question from Đức has not been answered yet." : ""}`,
        draft: "@Vũ Thị Hằng IT-00 is 1 day late. Please update the list of access outside the asset ledger before 17:00 today so I can finalize the 15/12 recovery schedule.",
        task: "IT-00",
        ch: "noibo",
        label: "Insert draft reminder to IT",
      }
    if (role === "ql")
      return {
        text: "Handover: 1/8 items accepted, 1 returned because Nguyễn Tuấn Anh has no access to the revenue data warehouse. You are the one who asks IT to grant access.",
        draft: "@Vũ Thị Hằng please grant Nguyễn Tuấn Anh read access to the revenue data warehouse before 10/12 so they can accept the handover of \"Internal Q4 report\" from Đức.",
        task: "NV-02",
        ch: "noibo",
        label: "Insert draft access request",
      }
    if (role === "nv") return { text: "Your next tasks: send the remaining handover items before 03/12 and submit the advance documents before 10/12. On 15/12, move your personal files before 17:00.", link: "/my-offboarding", label: "Open the leaver portal" }
    if (role === "nb") return { text: "You have 5 items waiting for confirmation, due 11/12. The Payment v2 walkthrough is at 14:00 on 24/11.", link: "/handover", label: "Open the handover screen" }
    if (role === "it")
      return {
        text: "IT-00 is 1 day late. On 15/12: take back devices at 10:00, lock accounts at 17:30 and turn on email forwarding for 30 days (requested by the manager, logged).",
        draft: "Finished reviewing access outside the asset ledger: maintainer of payment-api, crm-sync; ci-bot. Added to tickets IT-01 and IT-03.",
        task: "IT-00",
        ch: "noibo",
        label: "Insert draft update",
      }
    if (role === "kt") return { text: 'Outstanding: advance of 3,000,000 VND (TU-1123), waiting for Đức to submit documents before 10/12. No reply by the deadline leads to escalation; it is not treated as "clear".' }
    if (role === "cb") return { text: "On 15/12 at 15:00 you sign the minutes with Đức (replacing Lê Thanh Mai, who is on leave). Payment is due 04/01/2027." }
    return null
  },
  countdown: ({ role, visible }) => {
    const isDone = (s: string) => s === "xong" || s === "na" || s === "ton"
    const mine = visible.filter((t) => t.own === role && !isDone(t.st))
    const me = role === "nv"
    return (
      <div className="grid grid-cols-1 gap-3 md:grid-cols-3">
        <div className="rounded-xl border border-stroke2 bg-bg1 p-4">
          <div className="hrm-caption">Until the last working day</div>
          <div className="hrm-title3">19 working days</div>
          <div className="hrm-caption">Accounts locked at 17:30 on 15/12</div>
        </div>
        <div className="rounded-xl border border-stroke2 bg-bg1 p-4">
          <div className="hrm-caption">{me ? "Your open tasks" : "My open tasks"}</div>
          <div className="hrm-title3">{mine.length}</div>
          <div className="hrm-caption">{mine.length ? `Next: ${me ? mine[0].nv : mine[0].name} · due ${mine[0].due}` : "No tasks are waiting for you"}</div>
        </div>
        <div className="rounded-xl border border-stroke2 bg-bg1 p-4">
          <div className="hrm-caption">Overall case progress</div>
          <div className="hrm-title3">{visible.filter((t) => isDone(t.st)).length}/{visible.length}</div>
          <div className="hrm-caption">Payment due 04/01/2027 (LWD + 14 working days)</div>
        </div>
      </div>
    )
  },
  initialPhase: 1,
}
