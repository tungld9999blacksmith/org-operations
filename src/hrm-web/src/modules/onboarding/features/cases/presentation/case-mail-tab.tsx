import * as React from "react"
import { Send } from "lucide-react"
import { cn } from "cn"

import { Button } from "@/shared/components/ui/button"
import { AiSuggestion, MessageBar } from "@/shared/components/primitives"
import { Tag } from "@/shared/components/status-badge"
import { useToast } from "@/shared/components/toast"
import type { LetterKey, OnbCase } from "@/modules/onboarding/mocks/case.data"
import { demoStamp, updateCase } from "@/modules/onboarding/services/case.store"
import { addWorkingDays, fmtDate, WEEKDAY_LONG } from "@/shared/lib/dates"

/** `task`: checklist task that closes when the letter is sent. */
const LETTERS: { key: LetterKey; name: string; when: string; task?: string }[] = [
  { key: "welcome", name: "Thư chào mừng và thông tin onboarding", when: "D-7", task: "HR-02" },
  { key: "firstday", name: "Thư nhắc ngày đầu", when: "D-1", task: "HR-04" },
  { key: "policy", name: "Bộ policy, nội quy cần đọc", when: "D0" },
]

export function CaseMailTab({ c }: { c: OnbCase }) {
  const toast = useToast()
  const [key, setKey] = React.useState<LetterKey>("firstday")
  const [tip, setTip] = React.useState<"open" | "applied" | "dismissed">("open")
  const letter = LETTERS.find((l) => l.key === key)!
  const sent = c.mail[key]
  const locked = !!sent || c.state === "huy" || c.state === "dong"

  return (
    <div className="grid grid-cols-1 items-start gap-4 lg:grid-cols-[240px_minmax(0,1fr)]">
      <div className="flex flex-col gap-1 rounded-xl border border-stroke2 bg-bg1 p-2" role="group" aria-label="Chọn thư">
        {LETTERS.map((l) => (
          <button
            key={l.key}
            type="button"
            aria-current={l.key === key}
            onClick={() => setKey(l.key)}
            className={cn("flex flex-col items-start rounded-lg px-3 py-2 text-left hover:bg-bg3", l.key === key && "bg-brand-bg2 hover:bg-brand-bg2")}
          >
            <span className="font-semibold">{l.name}</span>
            <span className="hrm-caption">
              Gửi lúc {l.when} · {c.mail[l.key] ? `Đã gửi ${c.mail[l.key]}` : "Chưa gửi"}
            </span>
          </button>
        ))}
      </div>
      <div className="flex min-w-0 flex-col gap-4">
        <div className="flex flex-col gap-1">
          <span className="text-[12px] leading-4 font-semibold text-fg2">Gửi tới</span>
          <div className="flex flex-wrap gap-2">
            <Tag>{c.name} · email cá nhân</Tag>
            <Tag>CC: {c.manager}</Tag>
          </div>
        </div>
        <div className="flex flex-col gap-1">
          <span id="letter-label" className="text-[12px] leading-4 font-semibold text-fg2">
            Nội dung
          </span>
          <div
            key={key}
            role="textbox"
            aria-multiline="true"
            aria-labelledby="letter-label"
            aria-readonly={locked}
            tabIndex={0}
            contentEditable={!locked}
            suppressContentEditableWarning
            className="rounded-xl border border-stroke2 bg-bg1 p-4 [&_p]:mb-3 [&_p:last-child]:mb-0"
          >
            <LetterBody c={c} letter={key} extraLine={key === "firstday" && tip === "applied"} />
          </div>
          <span className="hrm-caption">Phần tô xanh do hệ thống điền từ hồ sơ. Sửa trên hồ sơ nếu sai, không sửa trong thư.</span>
        </div>
        {sent ? (
          <MessageBar intent="success">Đã gửi lúc {sent} bởi Mai Phương.</MessageBar>
        ) : (
          !locked && (
            <>
              {key === "firstday" && tip === "open" && (
                <AiSuggestion
                  onApply={() => {
                    setTip("applied")
                    toast("Đã chèn gợi ý. Kiểm tra lại trước khi gửi.", "info")
                  }}
                  onDismiss={() => setTip("dismissed")}
                >
                  Thêm một câu về việc mang theo laptop cá nhân là không cần thiết, vì IT đã chuẩn bị máy. Nhân viên mới thường hỏi điều này trong ngày đầu.
                </AiSuggestion>
              )}
              <div className="flex justify-end gap-2">
                <Button variant="ghost" onClick={() => toast("Đã lưu nháp thư.")}>
                  Lưu nháp
                </Button>
                <Button
                  onClick={() => {
                    const { task, name } = letter
                    updateCase(c.id, (x) => ({ ...x, mail: { ...x.mail, [key]: demoStamp() }, st: task ? { ...x.st, [task]: "xong" } : x.st }), `gửi "${name}"${task ? ` (${task})` : ""}`)
                    toast(`Đã gửi "${name}" cho ${c.name}.${task ? ` ${task} hoàn thành.` : ""}`)
                  }}
                >
                  <Send />
                  Gửi thư
                </Button>
              </div>
            </>
          )
        )}
      </div>
    </div>
  )
}

/** Value filled in from the case, highlighted so HR knows not to retype it. */
const V = ({ children }: { children: React.ReactNode }) => <span className="rounded-sm bg-sapphire-tint px-1 text-sapphire-fg">{children}</span>

/** Memoised: the text is editable, so React must not re-render it for unrelated state changes. */
const LetterBody = React.memo(function LetterBody({ c, letter, extraLine }: { c: OnbCase; letter: LetterKey; extraLine: boolean }) {
  const d0 = `${WEEKDAY_LONG[c.d0.getDay()]}, ${fmtDate(c.d0)}`
  if (letter === "welcome")
    return (
      <>
        <p>
          Chào <V>{c.name}</V>,
        </p>
        <p>
          Chúc mừng bạn gia nhập <V>{c.dept}</V> ở vị trí <V>{c.position}</V>. Ngày đi làm chính thức: <V>{d0}</V>.
        </p>
        <p>
          Trước ngày đi làm, bạn vui lòng vào cổng nhân viên mới để đồng ý xử lý dữ liệu cá nhân và nộp bản mềm hồ sơ trước <V>{fmtDate(addWorkingDays(c.d0, -3))}</V>.
        </p>
        <p>Phòng Nhân sự</p>
      </>
    )
  if (letter === "policy")
    return (
      <>
        <p>
          Chào <V>{c.name}</V>,
        </p>
        <p>
          Bạn cần đọc và xác nhận 6 văn bản trên cổng nhân viên trước <V>{fmtDate(addWorkingDays(c.d0, 3))}</V>: Nội quy lao động, Quy chế bảo mật thông tin, Quy chế chấm công, Chính sách nghỉ phép, Quy tắc ứng xử,
          Hướng dẫn an toàn toà nhà.
        </p>
        <p>Phòng Nhân sự</p>
      </>
    )
  return (
    <>
      <p>
        Chào <V>{c.name}</V>,
      </p>
      <p>
        <V>{d0}</V> là ngày đầu tiên của bạn ở vị trí <V>{c.position}</V>, <V>{c.dept}</V>. Phòng Nhân sự gửi bạn thông tin để bắt đầu thuận lợi:
      </p>
      <p>
        • Giờ có mặt: <V>08:30</V> tại <V>sảnh tầng 1, {c.location}</V>. Người đón: <V>Mai Phương (HR)</V>, điện thoại <V>0912 345 678</V>.<br />• Gửi xe: <V>hầm B1, khu xe máy, cổng phía Đông</V>. Đưa email
        này cho bảo vệ để nhận vé tạm.
        <br />• Trang phục: lịch sự, công sở.
        <br />• Mang theo bản gốc <V>CCCD, bằng đại học, giấy khai sinh</V> để đối chiếu; HR trả lại ngay sau khi đối chiếu.
        {extraLine && (
          <span>
            <br />• Bạn không cần mang laptop cá nhân; IT đã chuẩn bị máy làm việc.
          </span>
        )}
      </p>
      <p>
        Lịch ngày đầu: 08:30 nhận thẻ và thiết bị · 09:00 định hướng hội nhập · 13:30 gặp quản lý <V>{c.manager}</V> và buddy <V>{c.buddy || "(quản lý sẽ giới thiệu)"}</V>.
      </p>
      <p>
        Hẹn gặp bạn.
        <br />
        Phòng Nhân sự
      </p>
    </>
  )
})
