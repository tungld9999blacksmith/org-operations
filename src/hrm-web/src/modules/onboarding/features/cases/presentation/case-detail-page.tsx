import * as React from "react"
import { Link, useParams } from "react-router-dom"
import { AlertTriangle, CalendarDays, Check, FileText, Mail } from "lucide-react"

import { Button, buttonVariants } from "@/shared/components/ui/button"
import { AiSuggestion, EmptyState, KeyValue, MessageBar, Page, PageHeader, Panel, ProgressBar, TabBar } from "@/shared/components/primitives"
import { StatusBadge } from "@/shared/components/status-badge"
import { useToast } from "@/shared/components/toast"
import { CASES, caseStats, DOC_TYPES, SIDES, type Side } from "@/modules/onboarding/mocks/case.data"
import { CASE_STATE, DOC_STATE, TASK_STATE } from "@/modules/onboarding/config/status.config"
import { fmtDate, fmtDayMonth } from "@/shared/lib/dates"

type Tab = "tasks" | "docs" | "mail" | "hist"

/** P-ONB-04 Hồ sơ một người mới: checklist theo bên, giấy tờ, thư, lịch sử; thẻ sẵn sàng D-1. */
export function CaseDetailPage() {
  const { caseId } = useParams()
  const toast = useToast()
  const [tab, setTab] = React.useState<Tab>("tasks")
  const c = CASES.find((x) => x.id === caseId)
  if (!c) return <EmptyState icon={FileText} title="Không tìm thấy hồ sơ" />
  const s = caseStats(c)
  const st = CASE_STATE[c.state]

  return (
    <Page>
      <PageHeader
        breadcrumb={
          <>
            <Link to="/onboarding" className="hover:underline">
              Onboarding
            </Link>
            <span>›</span>
            <span>{c.id}</span>
          </>
        }
        title={c.name}
        description={`${c.position} · ${c.dept} · ${c.location}`}
        actions={
          <>
            {c.processId && (
              <Link className={buttonVariants({ variant: "outline" })} to={`/onboarding/processes/${c.processId}`}>
                Mở process
              </Link>
            )}
            <Link className={buttonVariants({ variant: "outline" })} to={`/onboarding/track/${c.id}`}>
              Theo dõi chung
            </Link>
            <Button disabled={!s.ready || c.state === "huy"} onClick={() => toast("Prototype: đóng hồ sơ kiểm tra BR-ONB-14 trước khi đóng.", "info")}>
              Đóng hồ sơ
            </Button>
          </>
        }
      />
      {c.cancel && <MessageBar intent="warning">Hồ sơ đã huỷ: {c.cancel}. Ticket thu hồi cho thứ đã cấp được tạo tự động (BR-ONB-12).</MessageBar>}
      <Panel>
        <KeyValue
          className="md:grid-cols-[auto_1fr_auto_1fr]"
          items={[
            ["Trạng thái", <StatusBadge key="s" tone={st.tone} icon={st.icon}>{st.label}</StatusBadge>],
            ["Ngày đi làm", fmtDate(c.d0)],
            ["Quản lý", c.manager],
            ["Buddy", c.buddy || "Chưa chỉ định"],
            ["Hợp đồng", c.contract],
            ["Mẫu", c.template],
          ]}
        />
      </Panel>
      <div className="grid grid-cols-1 gap-4 lg:grid-cols-[minmax(0,1fr)_340px]">
        <div className="flex flex-col gap-3">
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
          {tab === "tasks" &&
            (Object.keys(SIDES) as Side[]).map((side) => {
              const ts = s.tasks.filter((t) => t.side === side)
              return (
                <Panel key={side} title={SIDES[side]} actions={<span className="hrm-caption">{ts.filter((t) => t.state === "xong").length}/{ts.length}</span>} bodyClassName="p-0">
                  <ul className="divide-y divide-stroke2">
                    {ts.map((t) => {
                      const ts2 = TASK_STATE[t.state]
                      return (
                        <li key={t.code} className="grid grid-cols-[64px_minmax(0,1fr)_auto] items-center gap-3 px-4 py-2">
                          <span className="hrm-caption tabular-nums">{t.code}</span>
                          <div className="min-w-0">
                            <div className={t.state === "xong" ? "text-fg3 line-through" : ""}>{t.name}</div>
                            <div className="hrm-caption">
                              {t.owner} · hạn {fmtDayMonth(t.due)}
                              {!t.required && " · tuỳ chọn"}
                              {t.ticket && " · có ticket"}
                              {t.late && <span className="font-semibold text-err-fg"> · trễ hạn</span>}
                            </div>
                          </div>
                          <StatusBadge tone={ts2.tone} icon={ts2.icon}>
                            {ts2.label}
                          </StatusBadge>
                        </li>
                      )
                    })}
                  </ul>
                </Panel>
              )
            })}
          {tab === "docs" && (
            <Panel bodyClassName="p-0">
              <ul className="divide-y divide-stroke2">
                {DOC_TYPES.map(([code, name]) => {
                  const d = DOC_STATE[c.docs[code] ?? "chua"]
                  return (
                    <li key={code} className="flex items-center gap-3 px-4 py-2">
                      <FileText className="size-4 text-fg3" aria-hidden />
                      <span className="flex-1">
                        {name}
                        {c.deferredDue?.[code] && <span className="hrm-caption"> · hạn bổ sung {c.deferredDue[code]}</span>}
                      </span>
                      <StatusBadge tone={d.tone} icon={d.icon}>
                        {d.label}
                      </StatusBadge>
                    </li>
                  )
                })}
              </ul>
              {(c.flags ?? 0) > 0 && (
                <div className="border-t border-stroke2 p-4">
                  <MessageBar intent="warning">
                    {c.flags} cờ cần HR Admin xử lý.{" "}
                    <Link to="/onboarding/review" className="text-sapphire-fg underline">
                      Mở kiểm tra giấy tờ
                    </Link>
                  </MessageBar>
                </div>
              )}
            </Panel>
          )}
          {tab === "mail" && (
            <Panel bodyClassName="p-0">
              <ul className="divide-y divide-stroke2">
                {(
                  [
                    ["welcome", "Thư chào mừng, thông tin onboarding"],
                    ["firstday", "Thư nhắc ngày đầu: gửi xe, trang phục, lịch"],
                  ] as const
                ).map(([k, name]) => (
                  <li key={k} className="flex items-center gap-3 px-4 py-2">
                    <Mail className="size-4 text-fg3" aria-hidden />
                    <span className="flex-1">{name}</span>
                    {c.mail[k] ? (
                      <StatusBadge tone="done" icon={Check}>
                        Đã gửi {c.mail[k]}
                      </StatusBadge>
                    ) : (
                      <Button variant="outline" size="sm" onClick={() => toast("Đã mở nháp thư. Dữ liệu điền từ hồ sơ; bạn bấm gửi (BR-ONB-10).", "info")}>
                        Soạn thư
                      </Button>
                    )}
                  </li>
                ))}
              </ul>
            </Panel>
          )}
          {tab === "hist" && (
            <Panel>
              <ol className="flex flex-col gap-2">
                {[
                  ["17/11/2026 08:00", "Hệ thống", "IT-01 trễ hạn 1 ngày. Đã nhắc IT · Phạm Minh Khoa."],
                  ["16/11/2026 15:10", "Mai Phương", "Cập nhật Thông tin chính (phiên bản 2): giờ có mặt 08:30."],
                  ["13/11/2026 21:20", c.name, "Nộp bản mềm hồ sơ cá nhân."],
                  ["06/11/2026 09:12", "Mai Phương", "Tạo hồ sơ từ process, phát 12 ticket."],
                ].map(([at, who, what]) => (
                  <li key={at} className="grid grid-cols-[140px_1fr] gap-3">
                    <span className="hrm-caption tabular-nums">{at}</span>
                    <span>
                      <b>{who}</b> {what}
                    </span>
                  </li>
                ))}
              </ol>
            </Panel>
          )}
        </div>
        <aside className="flex flex-col gap-3">
          <Panel title="Sẵn sàng ngày đầu">
            <div className="flex flex-col gap-2">
              <ProgressBar value={s.pct} label={`Tiến độ ${s.pct}%`} />
              <div className="hrm-caption">
                {s.done}/{s.total} việc bắt buộc · {s.late} việc trễ
              </div>
              {s.ready ? (
                <StatusBadge tone="done" icon={Check}>
                  Đủ điều kiện D-1
                </StatusBadge>
              ) : (
                <ul className="flex flex-col gap-1">
                  {s.missing.map((t) => (
                    <li key={t.code} className="flex items-start gap-1.5">
                      {t.late ? <AlertTriangle className="mt-0.5 size-3.5 text-err-fg" /> : <CalendarDays className="mt-0.5 size-3.5 text-fg3" />}
                      <span>
                        {t.name}
                        <span className="hrm-caption block">
                          {t.owner} · hạn {fmtDayMonth(t.due)}
                        </span>
                      </span>
                    </li>
                  ))}
                </ul>
              )}
            </div>
          </Panel>
          {s.late > 0 && (
            <AiSuggestion meta="AI tóm tắt rủi ro; hạn và việc trễ do hệ thống tính." applyLabel="Nhắc người giữ việc" onApply={() => toast("Đã gửi nhắc tới người giữ việc trễ.")}>
              {`${s.late} việc trễ: ${s.tasks
                .filter((t) => t.late)
                .map((t) => `${t.code} (${t.owner})`)
                .join(", ")}. Nếu laptop chưa có trước 14:00 hôm nay, đề nghị IT cấp máy dự phòng để kịp ngày đầu.`}
            </AiSuggestion>
          )}
        </aside>
      </div>
    </Page>
  )
}
