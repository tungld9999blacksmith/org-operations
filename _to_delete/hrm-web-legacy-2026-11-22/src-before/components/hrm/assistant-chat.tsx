import * as React from "react"
import { ArrowUp, Sparkles } from "lucide-react"
import { cn } from "cn"

import { Button } from "@/components/ui/button"

export type AssistantReply = {
  text: string
  /** Data source of the answer, shown below it. */
  source?: string
  /** Suggested action buttons; they run only when the user selects them (AI-1). */
  actions?: { label: string; onClick: () => void }[]
}

type Msg = { from: "user" | "ai"; text: string; source?: string; actions?: AssistantReply["actions"] }

type Props = {
  title: string
  subtitle?: string
  intro: string
  suggestions: string[]
  respond: (question: string) => AssistantReply
  placeholder?: string
  className?: string
}

/**
 * Assistant panel: answers from process data, with an AI label and action buttons that wait for the user.
 * Note Q-27: BR-COM-04 forbids an assistant chat; this panel is kept until HR decides.
 */
export function AssistantChat({ title, subtitle, intro, suggestions, respond, placeholder = "Enter a question", className }: Props) {
  const [msgs, setMsgs] = React.useState<Msg[]>([{ from: "ai", text: intro }])
  const [q, setQ] = React.useState("")
  const listRef = React.useRef<HTMLDivElement>(null)

  React.useEffect(() => {
    listRef.current?.scrollTo({ top: listRef.current.scrollHeight })
  }, [msgs])

  const ask = (text: string) => {
    const t = text.trim()
    if (!t) return
    const r = respond(t)
    setMsgs((m) => [...m, { from: "user", text: t }, { from: "ai", text: r.text, source: r.source, actions: r.actions }])
    setQ("")
  }

  return (
    <section className={cn("flex min-h-0 flex-col rounded-xl border border-stroke2 bg-bg1", className)} aria-label={title}>
      <header className="border-b border-stroke2 px-4 py-3">
        <div className="hrm-subtitle2 flex items-center gap-1.5">
          <Sparkles className="size-4 text-sapphire-fg" aria-hidden />
          {title}
        </div>
        {subtitle && <div className="hrm-caption mt-0.5">{subtitle}</div>}
      </header>
      <div ref={listRef} className="flex min-h-0 flex-1 flex-col gap-2 overflow-y-auto p-3" aria-live="polite">
        {msgs.map((m, i) =>
          m.from === "user" ? (
            <div key={i} className="ml-8 self-end rounded-xl bg-brand-bg2 px-3 py-2 whitespace-pre-line">
              {m.text}
            </div>
          ) : (
            <div key={i} className="mr-4 rounded-xl border border-sapphire-stroke bg-sapphire-tint px-3 py-2">
              <div className="mb-0.5 flex items-center gap-1 text-[12px] leading-4 font-semibold text-sapphire-fg">
                <Sparkles className="size-3" aria-hidden />
                AI suggestion
              </div>
              <div className="whitespace-pre-line">{m.text}</div>
              {m.source && <div className="hrm-caption mt-1">Source: {m.source}</div>}
              {m.actions && m.actions.length > 0 && (
                <div className="mt-2 flex flex-wrap gap-2">
                  {m.actions.map((a) => (
                    <Button key={a.label} size="sm" variant="outline" onClick={a.onClick}>
                      {a.label}
                    </Button>
                  ))}
                </div>
              )}
            </div>
          ),
        )}
      </div>
      <div className="flex gap-1.5 overflow-x-auto border-t border-stroke2 px-3 py-2">
        {suggestions.map((s) => (
          <button
            key={s}
            type="button"
            onClick={() => ask(s)}
            className="h-7 shrink-0 rounded-full border border-sapphire-stroke px-3 text-[12px] whitespace-nowrap text-sapphire-fg hover:bg-sapphire-tint"
          >
            {s}
          </button>
        ))}
      </div>
      <form
        className="flex items-end gap-2 border-t border-stroke2 p-3"
        onSubmit={(e) => {
          e.preventDefault()
          ask(q)
        }}
      >
        <label className="sr-only" htmlFor={`as-${title}`}>
          {placeholder}
        </label>
        <textarea
          id={`as-${title}`}
          value={q}
          onChange={(e) => setQ(e.target.value)}
          onKeyDown={(e) => {
            if (e.key === "Enter" && !e.shiftKey) {
              e.preventDefault()
              ask(q)
            }
          }}
          rows={2}
          placeholder={placeholder}
          className="hrm-field-input min-h-0 flex-1 resize-none py-2"
        />
        <Button type="submit" aria-label="Submit">
          <ArrowUp />
          Submit
        </Button>
      </form>
    </section>
  )
}
