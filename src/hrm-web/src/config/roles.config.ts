import { ClipboardList, FileCheck2, Filter, GraduationCap, Handshake, Home, Inbox, LayoutDashboard, LogOut, Plus, User, type LucideIcon } from "lucide-react"

import { createStore } from "@/shared/lib/store"

export type ModuleKey = "onboarding" | "offboarding"
export type NavItem = { to: string; label: string; icon: LucideIcon; end?: boolean }
export type RoleDef = { key: string; label: string; person: string; group: string; see: string; not: string; nav: NavItem[] }

const ONB_TRACK = "/onboarding/track/ONB-2611-014"
const OFB_TRACK = "/offboarding/track/OFB-2612-001"

/**
 * Vai trò dùng cho prototype ("Xem với vai trò"). Mục tiêu V1: vai trò lấy từ token SSO,
 * backend cưỡng chế quyền; frontend chỉ ẩn/hiện.
 */
export const ROLES: Record<ModuleKey, RoleDef[]> = {
  onboarding: [
    {
      key: "hr",
      label: "HR Onboarding",
      person: "Mai Phương",
      group: "Phòng Nhân sự",
      see: "Lập và phát hành process, chỉ định phòng ban hoặc người, tạo ticket, theo dõi quá hạn.",
      not: "Không duyệt thay back-office.",
      nav: [
        { to: "/onboarding", label: "Tổng quan", icon: Home, end: true },
        { to: "/onboarding/processes", label: "Process onboarding", icon: Plus },
        { to: "/onboarding/review", label: "Kiểm tra giấy tờ", icon: FileCheck2 },
        { to: "/onboarding/sessions", label: "Định hướng, đào tạo", icon: GraduationCap },
        { to: "/onboarding/templates", label: "Mẫu onboarding", icon: ClipboardList },
        { to: ONB_TRACK, label: "Theo dõi chung", icon: Filter },
        { to: "/portal", label: "Xem như người mới", icon: User },
      ],
    },
    {
      key: "ad",
      label: "HR Admin",
      person: "Đoàn Thu Hương",
      group: "Phòng Nhân sự",
      see: "Kiểm tra giấy tờ, kết quả OCR, xác nhận trường định danh, đối chiếu bản gốc.",
      not: "Không lập process, không gửi ticket.",
      nav: [
        { to: "/onboarding/review", label: "Kiểm tra giấy tờ", icon: FileCheck2 },
        { to: ONB_TRACK, label: "Theo dõi chung", icon: Filter },
      ],
    },
    {
      key: "nv",
      label: "Người mới",
      person: "Phạm Thu Trang",
      group: "Người mới và phòng ban",
      see: "Việc tiếp theo, việc cần làm, nộp hồ sơ, policy, lịch; kênh chung trên màn theo dõi.",
      not: "Không thấy kênh nội bộ và việc nội bộ của các bộ phận.",
      nav: [
        { to: "/portal", label: "Cổng người mới", icon: Home },
        { to: ONB_TRACK, label: "Hành trình onboarding", icon: Filter },
      ],
    },
    {
      key: "ql",
      label: "Quản lý trực tiếp",
      person: "Lê Hồng Nhung",
      group: "Người mới và phòng ban",
      see: "Tiến độ của người mới trong team, việc của quản lý, trao đổi chung và nội bộ.",
      not: "Không xem ảnh giấy tờ cá nhân, giấy khám sức khoẻ.",
      nav: [{ to: ONB_TRACK, label: "Theo dõi chung", icon: Filter }],
    },
    ...(
      [
        ["it", "IT", "Phạm Minh Khoa"],
        ["hc", "Hành chính", "Nguyễn Thị Hoa"],
        ["cb", "C&B", "Lê Thanh Mai"],
        ["ld", "L&D", "Trần Quốc Việt"],
      ] as const
    ).map(([key, label, person]) => ({
      key,
      label,
      person,
      group: "Back-office, người hỗ trợ",
      see: `Hộp ticket của mình và của phòng ${label}: chấp nhận, phân công, đánh done kết quả; tiến độ chung.`,
      not: `Chỉ thấy ticket của ${label}; không xem giấy tờ cá nhân.`,
      nav: [
        { to: "/tickets", label: "Hộp ticket", icon: Inbox },
        { to: ONB_TRACK, label: "Theo dõi chung", icon: Filter },
      ],
    })),
  ],
  offboarding: [
    {
      key: "hr",
      label: "HR Offboarding",
      person: "Mai Phương",
      group: "Phòng Nhân sự",
      see: "Lập hồ sơ theo LWD, chỉ định, tạo ticket (thu hồi, khoá tài khoản, clearance), theo dõi quá hạn, đóng hồ sơ.",
      not: "Không xác nhận thay các bên; không xem nội dung bàn giao chi tiết của dự án.",
      nav: [
        { to: "/offboarding", label: "Hồ sơ offboarding", icon: LogOut, end: true },
        { to: OFB_TRACK, label: "Tiến độ chung", icon: Filter },
        { to: "/my-offboarding", label: "Xem như người nghỉ", icon: User },
      ],
    },
    {
      key: "nv",
      label: "Người nghỉ",
      person: "Lê Văn Đức",
      group: "Người nghỉ và phòng ban",
      see: "Việc trước LWD, bàn giao, tài sản và tài khoản, clearance, exit interview, giấy tờ, quyết toán.",
      not: "Không thấy kênh nội bộ và việc nội bộ của các bộ phận.",
      nav: [
        { to: "/my-offboarding", label: "Cổng nghỉ việc", icon: Home },
        { to: OFB_TRACK, label: "Tiến độ chung", icon: Filter },
      ],
    },
    {
      key: "nb",
      label: "Người nhận bàn giao",
      person: "Lê Minh Châu",
      group: "Người nghỉ và phòng ban",
      see: "Từng hạng mục bàn giao: xác nhận, hỏi lại, trả lại; buổi chuyển giao; quyền sẽ chuyển.",
      not: "Không thấy công nợ, quyết toán, exit interview.",
      nav: [
        { to: "/handover", label: "Nhận bàn giao", icon: Handshake },
        { to: OFB_TRACK, label: "Tiến độ chung", icon: Filter },
      ],
    },
    ...(
      [
        ["ql", "Quản lý trực tiếp", "Trần Thị Bình", "Người nghỉ và phòng ban", "Chỉ định người nhận, xác nhận bàn giao hoàn tất, theo dõi tiến độ."],
        ["it", "IT", "Vũ Thị Hằng", "Back-office", "Rà quyền, chuyển quyền, nhận lại thiết bị, khoá tài khoản."],
        ["hc", "Hành chính", "Nguyễn Thị Hoa", "Back-office", "Thu thẻ, vé xe, đồng phục, tủ."],
        ["kt", "Kế toán", "Đỗ Thị Thanh", "Back-office", "Clearance: không còn công nợ hoặc ghi khoản tồn kèm căn cứ."],
        ["cb", "C&B", "Hoàng Mỹ Linh", "Back-office", "Biên bản, quyết định chấm dứt, đầu vào quyết toán, BHXH."],
      ] as const
    ).map(([key, label, person, group, see]) => ({
      key,
      label,
      person,
      group,
      see,
      not: key === "kt" || key === "cb" ? "Không thấy nội dung bàn giao." : "Không thấy công nợ, quyết toán, exit interview.",
      nav: [{ to: OFB_TRACK, label: "Tiến độ chung", icon: LayoutDashboard }],
    })),
  ],
}

export const roleStore = createStore<Record<ModuleKey, string>>({ onboarding: "hr", offboarding: "hr" })

export const roleDef = (m: ModuleKey, key: string) => ROLES[m].find((r) => r.key === key) ?? ROLES[m][0]

export const moduleOfPath = (path: string): ModuleKey =>
  /^\/(offboarding|my-offboarding|handover)/.test(path) ? "offboarding" : "onboarding"
