import * as React from "react"
import { Link, useParams } from "react-router-dom"
import { CalendarDays, Check, FileText, Lock, X } from "lucide-react"

import { Button, buttonVariants } from "@/shared/components/ui/button"
import { AiSuggestion, EmptyState, MessageBar, Page, PageHeader, Panel, ProgressBar, TabBar } from "@/shared/components/primitives"
import { StatusBadge } from "@/shared/components/status-badge"
import { useToast } from "@/shared/components/toast"
import { caseStats, type OnbCase } from "@/modules/onboarding/mocks/case.data"
import { CASE_STATE } from "@/modules/onboarding/config/status.config"
import { relativeStart } from "@/modules/onboarding/services/case.format"
import { caseStore, isOpenCase } from "@/modules/onboarding/services/case.store"
import { CancelCaseDialog, ChangeDateDialog, CloseCaseDialog } from "@/modules/onboarding/features/cases/presentation/case-dialogs"
import { CaseDocsTab } from "@/modules/onboarding/features/cases/presentation/case-docs-tab"
import { CaseMailTab } from "@/modules/onboarding/features/cases/presentation/case-mail-tab"
import { CaseTasksTab } from "@/modules/onboarding/features/cases/presentation/case-tasks-tab"
import { fmtDate, WEEKDAY_SHORT } from "@/shared/lib/dates"

type Tab = "tasks" | "docs" | "mail" | "hist"

/** P-ONB-04 Hồ sơ một người mới: checklist theo bên, giấy tờ, thư, lịch sử; thẻ sẵn sàng D-1. */
export function CaseDetailPage() {
  const { caseId } = useParams()
  const c = caseStore.useStore((all) => all.find((x) => x.id === caseId))
  if (!c)
    return (
      <EmptyState icon={FileText} title="Không tìm thấy hồ sơ">
        <Link to="/onboarding" className="text-sapphire-fg underline">
          Về Tổng quan onboarding
        </Link>
      </EmptyState>
    )
  return <CaseDetail key={c.id} c={c} />
}

function CaseDetail({ c }: { c: OnbCase }) {
  const [tab, setTab] = React.useState<Tab>("tasks")
  const [dialog, setDialog] = React.useState<"date" | "cancel" | "close" | null>(null)
  const s = caseStats(c)
  const st = CASE_STATE[c.state]
  const close = () => setDialog(null)

  return (
    <Page>
      <PageHeader
        breadcrumb={
          <>
            <Link to="/onboarding" className="hover:underline">
              Onboarding
            </Link>
            <span>›</span>
            <span>{c.name}</span>
          </>
        }
        title={c.name}
        description={`${c.id} · ${c.position} · ${c.dept} · ${c.location} · mẫu ${c.template}`}
        actions={
          <>
            {c.processId && (
              <Link className={buttonVariants({ variant: "ghost" })} to={`/onboarding/processes/${c.processId}`}>
                Mở process
              </Link>
            )}
            <Link className={buttonVariants({ variant: "ghost" })} to={`/onboarding/track/${c.id}`}>
              Theo dõi chung
            </Link>
            {isOpenCase(c) && (
              <>
                <Button variant="outline" onClick={() => setDialog("date")}>
                  <CalendarDays />
                  Đổi ngày đi làm
                </Button>
                {c.state === "hoinhap" && (
                  <Button variant="outline" onClick={() => setDialog("close")}>
                    <Lock />
                    Đóng hồ sơ
                  </Button>
                )}
                <Button variant="destructive" onClick={() => setDialog("cancel")}>
                  <X />
                  Huỷ onboarding
                </Button>
              </>
            )}
          </>
        }
      />
      <Panel>
        <dl className="grid grid-cols-1 gap-4 sm:grid-cols-2 xl:grid-cols-4">
          <MetaCell label="Trạng thái">
            <StatusBadge tone={st.tone} icon={st.icon}>
              {st.label}
            </StatusBadge>
          </MetaCell>
          <MetaCell label="Ngày đi làm" sub={relativeStart(c)}>
            <span className="font-semibold tabular-nums">
              {WEEKDAY_SHORT[c.d0.getDay()]}, {fmtDate(c.d0)}
            </span>
          </MetaCell>
          <MetaCell label="Quản lý · Buddy" sub={c.buddy ? `Buddy: ${c.buddy}` : "Chưa chỉ định buddy"}>
            <span className="font-semibold">{c.manager}</span>
          </MetaCell>
          <MetaCell label="Tiến độ việc bắt buộc" sub={s.late > 0 && <span className="text-warn-fg">{s.late} việc trễ hạn</span>}>
            <span className="flex items-center gap-2">
              <ProgressBar value={s.pct} label="Tiến độ việc bắt buộc" />
              <span className="font-semibold tabular-nums">
                {s.done}/{s.total}
              </span>
            </span>
          </MetaCell>
        </dl>
      </Panel>
      <div className="grid grid-cols-1 items-start gap-4 xl:grid-cols-[minmax(0,1fr)_340px]">
        <div className="flex min-w-0 flex-col gap-3">
          <TabBar
            label="Nội dung hồ sơ"
            value={tab}
            onChange={setTab}
            tabs={[
              { value: "tasks", label: "Checklist" },
              { value: "docs", label: "Giấy tờ" },
              { value: "mail", label: "Thư, thông báo" },
              { value: "hist", label: "Lịch sử" },
            ]}
          />
          {tab === "tasks" && <CaseTasksTab c={c} tasks={s.tasks} />}
          {tab === "docs" && <CaseDocsTab c={c} />}
          {tab === "mail" && <CaseMailTab c={c} />}
          {tab === "hist" && <CaseHistory c={c} />}
        </div>
        <aside className="flex flex-col gap-3" aria-label="Tình trạng hồ sơ">
          <ReadyPanel c={c} s={s} />
          {c.id === "ONB-2611-014" && isOpenCase(c) && <RiskSuggestion />}
          {c.state === "huy" && (
            <MessageBar intent="info">
              <b>Đã huỷ.</b> {c.cancel}. Ticket đang mở đã đóng; thứ đã cấp có ticket thu hồi (BR-ONB-12).
            </MessageBar>
          )}
        </aside>
      </div>
      {dialog === "date" && <ChangeDateDialog c={c} onClose={close} />}
      {dialog === "cancel" && <CancelCaseDialog c={c} onClose={close} />}
      {dialog === "close" && <CloseCaseDialog c={c} onClose={close} />}
    </Page>
  )
}

function MetaCell({ label, sub, children }: { label: string; sub?: React.ReactNode; children: React.ReactNode }) {
  return (
    <div className="flex min-w-0 flex-col gap-1">
      <dt className="hrm-caption">{label}</dt>
      <dd>
        {children}
        {sub && <div className="hrm-caption">{sub}</div>}
      </dd>
    </div>
  )
}

function ReadyPanel({ c, s }: { c: OnbCase; s: ReturnType<typeof caseStats> }) {
  const started = c.state === "hoinhap" || c.state === "dong"
  return (
    <Panel
      title="Sẵn sàng ngày đầu"
      actions={
        started ? (
          <StatusBadge tone="approved" icon={Check}>
            Đã vào làm
          </StatusBadge>
        ) : c.state === "huy" ? undefined : s.ready ? (
          <StatusBadge tone="approved" icon={Check}>
            Sẵn sàng
          </StatusBadge>
        ) : (
          <StatusBadge tone="rejected" icon={X}>
            Chưa sẵn sàng
          </StatusBadge>
        )
      }
    >
      <p className="hrm-caption mb-3">{s.readiness.length} việc bắt buộc phải xong trước D-1 (BR-ONB-06).</p>
      <ul className="flex flex-col gap-2">
        {s.readiness.map((t) => {
          const ok = t.state === "xong" || t.state === "na"
          return (
            <li key={t.code} className="flex items-start gap-2">
              {ok ? <Check className="mt-0.5 size-4 shrink-0 text-ok-fg" aria-label="Đạt" /> : <X className="mt-0.5 size-4 shrink-0 text-err-fg" aria-label="Chưa đạt" />}
              <span className="min-w-0">
                {t.code} · {t.name}
                <span className="hrm-caption block">{t.state === "xong" ? "Hoàn thành" : t.state === "na" ? "Không áp dụng" : `Đang giữ: ${t.owner} · hạn ${fmtDate(t.due)}`}</span>
              </span>
            </li>
          )
        })}
      </ul>
    </Panel>
  )
}

function RiskSuggestion() {
  const toast = useToast()
  const [open, setOpen] = React.useState(true)
  if (!open) return null
  return (
    <AiSuggestion
      label="Gợi ý của AI · tóm tắt rủi ro"
      meta="Số liệu do hệ thống tính. Bạn quyết định có leo thang hay không."
      applyLabel="Leo thang 2 ticket IT"
      onApply={() => {
        toast("Đã leo thang IT-01, IT-02 tới trưởng bộ phận IT.")
        setOpen(false)
      }}
      onDismiss={() => setOpen(false)}
    >
      {
        "Laptop (IT-01) đã trễ 1 ngày và tài khoản (IT-02) hạn hôm nay. Nếu IT không xong trước 17:00, ngày mai Trang sẽ không có máy và tài khoản.\nGiấy tờ: ngày sinh trên bằng đại học khác CCCD, cần xử lý trước khi xác nhận hồ sơ (AD-01)."
      }
    </AiSuggestion>
  )
}

function CaseHistory({ c }: { c: OnbCase }) {
  const entries = c.history ?? [{ who: "Hệ thống", what: `tạo hồ sơ từ mẫu ${c.template}`, at: "—" }]
  return (
    <Panel>
      <ol className="flex flex-col">
        {entries.map((h, i) => (
          <li key={i} className="relative border-l border-stroke2 pb-4 pl-4 last:pb-0">
            <span className="absolute top-1.5 -left-1 size-2 rounded-full bg-brand" aria-hidden />
            <b>{h.who}</b> {h.what}
            <div className="hrm-caption tabular-nums">{h.at}</div>
          </li>
        ))}
      </ol>
    </Panel>
  )
}
