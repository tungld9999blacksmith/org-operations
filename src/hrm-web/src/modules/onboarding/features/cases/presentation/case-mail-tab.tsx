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
  { key: "welcome", name: "Welcome letter and onboarding information", when: "D-7", task: "HR-02" },
  { key: "firstday", name: "Day-one reminder letter", when: "D-1", task: "HR-04" },
  { key: "policy", name: "Policies and regulations to read", when: "D0" },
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
      <div className="flex flex-col gap-1 rounded-xl border border-stroke2 bg-bg1 p-2" role="group" aria-label="Select letter">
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
              Sent at {l.when} · {c.mail[l.key] ? `Sent ${c.mail[l.key]}` : "Not sent"}
            </span>
          </button>
        ))}
      </div>
      <div className="flex min-w-0 flex-col gap-4">
        <div className="flex flex-col gap-1">
          <span className="text-[12px] leading-4 font-semibold text-fg2">Send to</span>
          <div className="flex flex-wrap gap-2">
            <Tag>{c.name} · personal email</Tag>
            <Tag>CC: {c.manager}</Tag>
          </div>
        </div>
        <div className="flex flex-col gap-1">
          <span id="letter-label" className="text-[12px] leading-4 font-semibold text-fg2">
            Content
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
          <span className="hrm-caption">Text highlighted in blue is filled in by the system from the case. If it is wrong, correct the case, not the letter.</span>
        </div>
        {sent ? (
          <MessageBar intent="success">Sent at {sent} by Mai Phương.</MessageBar>
        ) : (
          !locked && (
            <>
              {key === "firstday" && tip === "open" && (
                <AiSuggestion
                  onApply={() => {
                    setTip("applied")
                    toast("Suggestion inserted. Check it before sending.", "info")
                  }}
                  onDismiss={() => setTip("dismissed")}
                >
                  Add a sentence saying that bringing a personal laptop is not necessary because IT has prepared one. New employees often ask this on day one.
                </AiSuggestion>
              )}
              <div className="flex justify-end gap-2">
                <Button variant="ghost" onClick={() => toast("Letter draft saved.")}>
                  Save draft
                </Button>
                <Button
                  onClick={() => {
                    const { task, name } = letter
                    updateCase(c.id, (x) => ({ ...x, mail: { ...x.mail, [key]: demoStamp() }, st: task ? { ...x.st, [task]: "xong" } : x.st }), `sent "${name}"${task ? ` (${task})` : ""}`)
                    toast(`Sent "${name}" to ${c.name}.${task ? ` ${task} completed.` : ""}`)
                  }}
                >
                  <Send />
                  Send letter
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
          Hello <V>{c.name}</V>,
        </p>
        <p>
          Congratulations on joining <V>{c.dept}</V> as <V>{c.position}</V>. Your official start date is <V>{d0}</V>.
        </p>
        <p>
          Before your start date, please open the new hire portal to consent to personal data processing and submit digital copies of your documents before <V>{fmtDate(addWorkingDays(c.d0, -3))}</V>.
        </p>
        <p>Human Resources</p>
      </>
    )
  if (letter === "policy")
    return (
      <>
        <p>
          Hello <V>{c.name}</V>,
        </p>
        <p>
          Please read and confirm 6 documents in the employee portal before <V>{fmtDate(addWorkingDays(c.d0, 3))}</V>: Labor regulations, Information security policy, Attendance policy, Leave policy, Code of conduct,
          Building safety guide.
        </p>
        <p>Human Resources</p>
      </>
    )
  return (
    <>
      <p>
        Hello <V>{c.name}</V>,
      </p>
      <p>
        <V>{d0}</V> is your first day as <V>{c.position}</V>, <V>{c.dept}</V>. Human Resources is sending you this information for a smooth start:
      </p>
      <p>
        • Arrival time: <V>08:30</V> at <V>the lobby, floor 1, {c.location}</V>. Welcomed by: <V>Mai Phương (HR)</V>, phone <V>0912 345 678</V>.<br />• Parking: <V>basement B1, motorbike area, east gate</V>. Show this
        email to the security guard to get a temporary pass.
        <br />• Dress code: smart, business attire.
        <br />• Bring the originals of your <V>citizen ID card, university degree, birth certificate</V> for verification; HR returns them right after checking.
        {extraLine && (
          <span>
            <br />• You do not need to bring your own laptop; IT has prepared a work laptop.
          </span>
        )}
      </p>
      <p>
        Day-one schedule: 08:30 receive badge and devices · 09:00 orientation · 13:30 meet your manager <V>{c.manager}</V> and buddy <V>{c.buddy || "(your manager will introduce them)"}</V>.
      </p>
      <p>
        See you soon.
        <br />
        Human Resources
      </p>
    </>
  )
})
