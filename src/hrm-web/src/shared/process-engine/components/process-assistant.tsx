import * as React from "react"

import { AssistantChat, type AssistantHandle, type AssistantReply } from "@/shared/components/assistant-chat"
import { useToast } from "@/shared/components/toast"
import type { AssistantContext, IntakeKind, IntakeRow, ProcessConfig } from "@/shared/process-engine/config"
import { nowText, planIssues, sortedSteps } from "@/shared/process-engine/engine"
import { attachDoc, newLibraryItem, type Update } from "@/shared/process-engine/mutations"
import type { Person, Process } from "@/shared/process-engine/types"
import { fmtDate, normalize } from "@/shared/lib/dates"
import { uid } from "@/shared/lib/store"

const SAMPLE_SOURCE = "dữ liệu mẫu của prototype, chưa đọc nội dung thật"
const SPREADSHEET = /\.(xlsx|xls|csv)$/i
const PERSONAL_FILE = /cv|ho.?so|cccd|scan|don.?nghi/i
/** Requests that contain dashes but are not a pasted list. */
const REQUEST = /xung dot|kiem tra|^doi |^chuyen |them chang|them buoc|tom tat|ve xe/

export type ProcessAssistantHandle = { intake: (kind: IntakeKind) => void }

type Props = { cfg: ProcessConfig; process: Process; update: Update; className?: string; ref?: React.Ref<ProcessAssistantHandle> }

/** Assistant of the process editor: data intake and plan changes. Every change waits for the user's click. */
export function ProcessAssistant({ cfg, process: p, update, className, ref }: Props) {
  const toast = useToast()
  const chat = React.useRef<AssistantHandle>(null)
  // Buttons of older answers run later, so they must read the current process.
  const latest = React.useRef(p)
  React.useEffect(() => {
    latest.current = p
  }, [p])

  const candidates = (text: string, rows: IntakeRow[], source?: string): AssistantReply => ({
    text,
    source,
    pick: {
      columns: ["Họ tên", "Chức danh", "Phòng ban"],
      rows: rows.map((r) => ({ cells: [r.name, r.title, r.dept], hint: r.hint, warn: "Chưa rõ, bổ sung sau" })),
      addLabel: `Thêm vào ${cfg.peopleStepTitle.toLowerCase()}`,
      onAdd: (idx) => {
        const now = latest.current
        if (now.type === "single" && now.people.length + idx.length > 1) {
          toast(`Process một người chỉ có 1 ${cfg.personNoun}. Tạo process nhiều người để thêm.`, "error")
          return
        }
        const people = idx.map((i): Person => {
          const r = rows[i]
          return { id: uid("p"), name: r.name, title: r.title, dept: r.dept, manager: r.manager ?? "", source: r.source, extra: r.extra }
        })
        update((x) => ({ ...x, people: [...x.people, ...people], selectedStepId: x.steps.find((s) => s.kind === "people")?.id ?? x.selectedStepId }))
        toast(`Đã thêm ${people.length} người.`)
        return `Đã thêm ${people.length} người vào chặng ${cfg.peopleStepTitle}.`
      },
    },
  })

  const samples = cfg.intakeSamples
  const scan = (file: string) => candidates(`Đã quét ${file} (OCR). Thông tin trích xuất:\n${samples.ocr.text}`, samples.ocr.rows, SAMPLE_SOURCE)

  const onFile = (file: File): AssistantReply => {
    if (SPREADSHEET.test(file.name)) return candidates(`Đọc được ${samples.excel.length} dòng từ ${file.name} (cột: Họ tên, Chức danh, Phòng ban):`, samples.excel, SAMPLE_SOURCE)
    if (PERSONAL_FILE.test(file.name)) return scan(file.name)
    const item = { ...newLibraryItem(file.name), source: `Tải lên ${fmtDate(cfg.clock)}` }
    update((x) => ({ ...x, library: [item, ...x.library] }))
    return {
      text: `Đã thêm ${file.name} vào Tài liệu đã import. Gắn vào chặng nào?`,
      choice: {
        label: "Chọn chặng",
        options: sortedSteps(p)
          .filter((s) => s.kind !== "people")
          .map((s) => ({ value: s.id, label: s.title })),
        onSelect: (id) => {
          update(attachDoc(id, item.id))
          return `Đã gắn vào "${latest.current.steps.find((s) => s.id === id)?.title ?? "chặng đã chọn"}".`
        },
      },
    }
  }

  const onLink = (url: string): AssistantReply => {
    const u = new URL(url)
    const from = /sharepoint/.test(u.host) ? "SharePoint" : /google/.test(u.host) ? "Google Drive" : /atlassian|confluence/.test(u.host) ? "Confluence" : u.host
    const last = u.pathname.split("/").filter(Boolean).pop() ?? u.host
    let name = last
    try {
      name = decodeURIComponent(last)
    } catch {
      // Keep the raw text when the address is not valid percent-encoding.
    }
    update((x) => ({ ...x, library: [{ id: uid("d"), name: name.replace(/-/g, " "), type: "LINK", source: from }, ...x.library] }))
    return { text: `Đã liên kết nguồn từ ${from}. Tài liệu mới trong thư mục này sẽ hiện ở Tài liệu đã import.` }
  }

  const ctx: AssistantContext = {
    update,
    openStep: (id) => update((x) => ({ ...x, selectedStepId: id })),
    copy: (text) => {
      const failed = () => toast("Không sao chép được. Chọn nội dung rồi nhấn Ctrl+C.", "error")
      if (!navigator.clipboard) failed()
      else navigator.clipboard.writeText(text).then(() => toast("Đã sao chép.", "info"), failed)
    },
    saveExport: (name, body) =>
      update((x) => ({ ...x, exported: [{ id: uid("e"), type: "AI", name, by: `AI tóm tắt · ${cfg.hrName} lưu`, ai: true, at: nowText(cfg), stepId: null, body }, ...x.exported] })),
  }

  const respond = (q: string): AssistantReply => {
    const rows = q
      .split("\n")
      .map((l) => l.split(/\s+[-–|]\s+|\t/).map((c) => c.trim()).filter(Boolean))
      .filter((c) => c.length >= 2)
    if (!rows.length || REQUEST.test(normalize(q))) return cfg.assistant(p, q, ctx)
    const findDept = (raw = "") => {
      const key = normalize(raw).replace("phong ", "").trim()
      return key ? (cfg.peopleDepts.find((d) => normalize(d).includes(key)) ?? "") : ""
    }
    return candidates(
      `Nhận ra ${rows.length} người từ văn bản:`,
      rows.map(([name, title, dept]) => ({ name, title, dept: findDept(dept), source: "Dán văn bản" })),
    )
  }

  const intake = (kind: IntakeKind) => {
    const label = cfg.intakeSources.find((s) => s.kind === kind)!.label
    if (kind === "system") chat.current?.say(label, candidates(samples.system.text, samples.system.rows, SAMPLE_SOURCE))
    if (kind === "excel") chat.current?.pickFile(".xlsx,.xls,.csv")
    if (kind === "ocr") chat.current?.say(`Tải lên ${samples.ocr.file}`, scan(samples.ocr.file))
    if (kind === "paste") chat.current?.prefill(samples.paste)
  }
  React.useImperativeHandle(ref, () => ({ intake }))

  const [issues] = React.useState(() => planIssues(p, cfg).length)
  return (
    <AssistantChat
      ref={chat}
      className={className}
      title={`Trợ lý ${cfg.module}`}
      subtitle="Nhập hồ sơ, tài liệu, liên kết nguồn và chỉnh kế hoạch. Bạn bấm Thêm hoặc Áp dụng."
      intro={`Gửi tệp, dán danh sách ${cfg.personNoun} hoặc đường dẫn tài liệu để nhập liệu. Mình cũng kiểm tra xung đột lịch, dời giờ, thêm chặng và tóm tắt kế hoạch.${
        issues ? `\n\nKế hoạch hiện có ${issues} điểm cần xem. Gõ "kiểm tra xung đột" để xem chi tiết.` : ""
      }`}
      suggestions={[
        { label: cfg.intakeSources[0].label, onClick: () => intake("system") },
        { label: "Quét PDF mẫu", onClick: () => intake("ocr") },
        { label: "Dán danh sách mẫu", onClick: () => intake("paste") },
        { label: "Liên kết SharePoint", onClick: () => chat.current?.openLink() },
        ...cfg.assistantSuggestions,
      ]}
      respond={respond}
      onFile={onFile}
      onLink={onLink}
      linkSample={`https://congty.sharepoint.com/sites/HR/${cfg.module === "onboarding" ? "Onboarding/Tuan-dau" : "Offboarding/Mau-bien-ban"}`}
      placeholder={`Dán danh sách ${cfg.personNoun}, đường dẫn tài liệu hoặc yêu cầu`}
    />
  )
}
