import { ClipboardList, FileCheck2, Filter, GraduationCap, Handshake, Home, Inbox, LayoutDashboard, LogOut, Plus, User, type LucideIcon } from "lucide-react"

import { createStore } from "@/lib/store"

export type ModuleKey = "onboarding" | "offboarding"
export type NavItem = { to: string; label: string; icon: LucideIcon; end?: boolean }
export type RoleDef = { key: string; label: string; person: string; group: string; see: string; not: string; nav: NavItem[] }

const ONB_TRACK = "/onboarding/track/ONB-2611-014"
const OFB_TRACK = "/offboarding/track/OFB-2612-001"

/**
 * Roles used by the prototype ("View as role"). V1 target: roles come from the SSO token,
 * the backend enforces permissions; the frontend only shows/hides.
 */
export const ROLES: Record<ModuleKey, RoleDef[]> = {
  onboarding: [
    {
      key: "hr",
      label: "HR Onboarding",
      person: "Mai Phương",
      group: "Human Resources",
      see: "Create and publish processes, assign departments or people, create tickets, track overdue items.",
      not: "Does not approve on behalf of the back office.",
      nav: [
        { to: "/onboarding", label: "Overview", icon: Home, end: true },
        { to: "/onboarding/processes", label: "Process onboarding", icon: Plus },
        { to: "/onboarding/review", label: "Document review", icon: FileCheck2 },
        { to: "/onboarding/sessions", label: "Orientation, training", icon: GraduationCap },
        { to: "/onboarding/templates", label: "Onboarding templates", icon: ClipboardList },
        { to: ONB_TRACK, label: "Shared tracking", icon: Filter },
        { to: "/portal", label: "View as new hire", icon: User },
      ],
    },
    {
      key: "ad",
      label: "HR Admin",
      person: "Đoàn Thu Hương",
      group: "Human Resources",
      see: "Review documents and OCR results, confirm identity fields, compare with originals.",
      not: "Does not create processes or send tickets.",
      nav: [
        { to: "/onboarding/review", label: "Document review", icon: FileCheck2 },
        { to: ONB_TRACK, label: "Shared tracking", icon: Filter },
      ],
    },
    {
      key: "nv",
      label: "New hire",
      person: "Phạm Thu Trang",
      group: "New hire and departments",
      see: "Next task, to-dos, document submission, policies, calendar; shared channel on the tracking screen.",
      not: "Cannot see the internal channel or the departments’ internal tasks.",
      nav: [
        { to: "/portal", label: "New hire portal", icon: Home },
        { to: ONB_TRACK, label: "Onboarding journey", icon: Filter },
      ],
    },
    {
      key: "ql",
      label: "Direct manager",
      person: "Lê Hồng Nhung",
      group: "New hire and departments",
      see: "Progress of new hires in the team, manager tasks, shared and internal discussion.",
      not: "Cannot view photos of personal documents or health certificates.",
      nav: [{ to: ONB_TRACK, label: "Shared tracking", icon: Filter }],
    },
    ...(
      [
        ["it", "IT", "Phạm Minh Khoa"],
        ["hc", "Administration", "Nguyễn Thị Hoa"],
        ["cb", "C&B", "Lê Thanh Mai"],
        ["ld", "L&D", "Trần Quốc Việt"],
      ] as const
    ).map(([key, label, person]) => ({
      key,
      label,
      person,
      group: "Back office, supporters",
      see: `Ticket inbox for themselves and for the department ${label}: accept, assign, mark results as done; shared progress.`,
      not: `Only sees tickets of ${label}; cannot view personal documents.`,
      nav: [
        { to: "/tickets", label: "Ticket inbox", icon: Inbox },
        { to: ONB_TRACK, label: "Shared tracking", icon: Filter },
      ],
    })),
  ],
  offboarding: [
    {
      key: "hr",
      label: "HR Offboarding",
      person: "Mai Phương",
      group: "Human Resources",
      see: "Create cases by LWD, assign, create tickets (recovery, account lock, clearance), track overdue items, close cases.",
      not: "Does not confirm on behalf of other parties; cannot view detailed project handover content.",
      nav: [
        { to: "/offboarding", label: "Offboarding cases", icon: LogOut, end: true },
        { to: OFB_TRACK, label: "Shared progress", icon: Filter },
        { to: "/my-offboarding", label: "View as leaver", icon: User },
      ],
    },
    {
      key: "nv",
      label: "Person on leave",
      person: "Lê Văn Đức",
      group: "Leaver and departments",
      see: "Tasks before the LWD, handover, assets and accounts, clearance, exit interview, documents, final settlement.",
      not: "Cannot see the internal channel or the departments’ internal tasks.",
      nav: [
        { to: "/my-offboarding", label: "Leaver portal", icon: Home },
        { to: OFB_TRACK, label: "Shared progress", icon: Filter },
      ],
    },
    {
      key: "nb",
      label: "Handover recipient",
      person: "Lê Minh Châu",
      group: "Leaver and departments",
      see: "Each handover item: confirm, ask back, return; transfer sessions; access to be transferred.",
      not: "Cannot see debts, final settlement or the exit interview.",
      nav: [
        { to: "/handover", label: "Receive handover", icon: Handshake },
        { to: OFB_TRACK, label: "Shared progress", icon: Filter },
      ],
    },
    ...(
      [
        ["ql", "Direct manager", "Trần Thị Bình", "Leaver and departments", "Assign recipients, confirm handover completion, track progress."],
        ["it", "IT", "Vũ Thị Hằng", "Back-office", "Review access, transfer access, take back devices, lock accounts."],
        ["hc", "Administration", "Nguyễn Thị Hoa", "Back-office", "Collect badge, parking pass, uniform, locker."],
        ["kt", "Accounting", "Đỗ Thị Thanh", "Back-office", "Clearance: no outstanding debt, or record the outstanding item with evidence."],
        ["cb", "C&B", "Hoàng Mỹ Linh", "Back-office", "Minutes, termination decision, final settlement input, social insurance."],
      ] as const
    ).map(([key, label, person, group, see]) => ({
      key,
      label,
      person,
      group,
      see,
      not: key === "kt" || key === "cb" ? "Cannot see handover content." : "Cannot see debts, final settlement or the exit interview.",
      nav: [{ to: OFB_TRACK, label: "Shared progress", icon: LayoutDashboard }],
    })),
  ],
}

export const roleStore = createStore<Record<ModuleKey, string>>({ onboarding: "hr", offboarding: "hr" })

export const roleDef = (m: ModuleKey, key: string) => ROLES[m].find((r) => r.key === key) ?? ROLES[m][0]

export const moduleOfPath = (path: string): ModuleKey =>
  /^\/(offboarding|my-offboarding|handover)/.test(path) ? "offboarding" : "onboarding"
