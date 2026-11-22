import { Check, Circle, Clock, Pencil, RefreshCw, RotateCcw, Users, X, type LucideIcon } from "lucide-react"

import type { BadgeTone } from "@/shared/components/status-badge"
import type { CaseState, DocState, TaskState } from "@/modules/onboarding/mocks/case.data"

type S = { tone: BadgeTone; icon: LucideIcon; label: string }

export const CASE_STATE: Record<CaseState, S> = {
  nhap: { tone: "draft", icon: Pencil, label: "Nháp" },
  chuanbi: { tone: "processing", icon: RefreshCw, label: "Đang chuẩn bị" },
  sansang: { tone: "approved", icon: Check, label: "Sẵn sàng ngày đầu" },
  hoinhap: { tone: "processing", icon: Users, label: "Đang hội nhập" },
  dong: { tone: "done", icon: Check, label: "Đã đóng" },
  huy: { tone: "new", icon: X, label: "Đã huỷ" },
}

export const TASK_STATE: Record<TaskState, S> = {
  chua: { tone: "draft", icon: Circle, label: "Chưa bắt đầu" },
  danglam: { tone: "processing", icon: RefreshCw, label: "Đang làm" },
  cho: { tone: "pending", icon: Clock, label: "Chờ xác nhận" },
  xong: { tone: "done", icon: Check, label: "Hoàn thành" },
  na: { tone: "new", icon: X, label: "Không áp dụng" },
}

export const DOC_STATE: Record<DocState, S> = {
  chua: { tone: "draft", icon: Circle, label: "Chưa nộp" },
  nop: { tone: "pending", icon: Clock, label: "Chờ kiểm tra" },
  bs: { tone: "returned", icon: RotateCcw, label: "Cần bổ sung" },
  no: { tone: "new", icon: Clock, label: "Bổ sung sau" },
  ok: { tone: "approved", icon: Check, label: "Đã chấp nhận" },
  goc: { tone: "done", icon: Check, label: "Đã đối chiếu bản gốc" },
}
