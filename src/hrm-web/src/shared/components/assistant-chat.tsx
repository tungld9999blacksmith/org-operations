import * as React from "react"
import { ArrowUp, Check, FileUp, Link2, Sparkles } from "lucide-react"
import { cn } from "cn"

import { Button } from "@/shared/components/ui/button"
import { Input } from "@/shared/components/ui/field"

export type AssistantAction = {
  label: string
  /** Return a text to replace the buttons with a "done" note. */
  onClick: () => string | void
  subtle?: boolean
}

export type AssistantReply = {
  text: string
  /** Data source of the answer, shown below it. */
  source?: string
  /** Suggested action buttons; they run only when the user selects them (AI-1). */
  actions?: AssistantAction[]
  /** Rows the user ticks before adding them. `onAdd` gets the ticked indexes; a returned text closes the table. */
  pick?: { columns: string[]; rows: { cells: string[]; hint?: string; warn?: string }[]; addLabel: string; onAdd: (indexes: number[]) => string | void }
  /** One follow-up choice, for example the step a new document belongs to. */
  choice?: { label: string; options: { value: string; label: string }[]; onSelect: (value: string) => string | void }
}

type Msg = { id: number; from: "user"; text: string } | { id: number; from: "ai"; reply: AssistantReply; doneNote?: string }

export type AssistantHandle = {
  /** Adds a user line and the answer to it. */
  say: (question: string, reply: AssistantReply) => void
  ask: (question: string) => void
  prefill: (text: string) => void
  pickFile: (accept?: string) => void
  openLink: () => void
}

type Props = {
  title: string
  subtitle?: string
  intro: string
  /** A text is asked as is; an object runs its own handler. */
  suggestions: (string | { label: string; onClick: () => void })[]
  respond: (question: string) => AssistantReply
  /** Shows the file button. */
  onFile?: (file: File) => AssistantReply
  /** Shows the link button. */
  onLink?: (url: string) => AssistantReply
  linkSample?: string
  placeholder?: string
  /** Hides the title bar when the container already has one. */
  bare?: boolean
  className?: string
  ref?: React.Ref<AssistantHandle>
}

const FILE_TYPES = ".pdf,image/*,.xlsx,.xls,.csv,.docx,.pptx"

/**
 * Assistant panel: answers from process data, with an AI label and action buttons that wait for the user.
 * Note Q-27: BR-COM-04 forbids an assistant chat; this panel is kept until HR decides.
 */
export function AssistantChat({ title, subtitle, intro, suggestions, respond, onFile, onLink, linkSample = "", placeholder = "Enter a question", bare, className, ref }: Props) {
  const id = React.useId()
  const [msgs, setMsgs] = React.useState<Msg[]>([{ id: 0, from: "ai", reply: { text: intro } }])
  const [q, setQ] = React.useState("")
  const [link, setLink] = React.useState<string | null>(null)
  const [linkError, setLinkError] = React.useState("")
  const listRef = React.useRef<HTMLDivElement>(null)
  const textRef = React.useRef<HTMLTextAreaElement>(null)
  const fileRef = React.useRef<HTMLInputElement>(null)

  React.useEffect(() => {
    listRef.current?.scrollTo({ top: listRef.current.scrollHeight })
  }, [msgs])

  const say = (question: string, reply: AssistantReply) =>
    setMsgs((m) => [...m, { id: m.length, from: "user", text: question }, { id: m.length + 1, from: "ai", reply }])
  const finish = (msgId: number, note: string | void) => {
    if (note) setMsgs((all) => all.map((m) => (m.id === msgId && m.from === "ai" ? { ...m, doneNote: note } : m)))
  }
  const openLink = () => {
    setLinkError("")
    setLink(linkSample)
  }

  const addLink = (url: string) => {
    if (!onLink) return
    if (!/^https?:\/\/[^/\s]+/.test(url)) {
      setLinkError("Enter a link starting with https://")
      return
    }
    say(url, onLink(url))
    setLink(null)
    setLinkError("")
  }

  const ask = (text: string) => {
    const t = text.trim()
    if (!t) return
    setQ("")
    if (onLink && /^https?:\/\/\S+$/.test(t)) addLink(t)
    else say(t, respond(t))
  }

  React.useImperativeHandle(ref, () => ({
    say,
    ask,
    prefill: (text) => {
      setQ(text)
      textRef.current?.focus()
    },
    pickFile: (accept = FILE_TYPES) => {
      const el = fileRef.current
      if (!el) return
      el.accept = accept
      el.click()
      el.accept = FILE_TYPES
    },
    openLink,
  }))

  return (
    <section className={cn("flex min-h-0 flex-col bg-bg1", !bare && "rounded-xl border border-stroke2", className)} aria-label={title}>
      {!bare && (
        <header className="border-b border-stroke2 px-4 py-3">
          <div className="hrm-subtitle2 flex items-center gap-1.5">
            <Sparkles className="size-4 text-sapphire-fg" aria-hidden />
            {title}
          </div>
          {subtitle && <div className="hrm-caption mt-0.5">{subtitle}</div>}
        </header>
      )}
      <div ref={listRef} className="flex min-h-0 flex-1 flex-col gap-2 overflow-y-auto p-3" aria-live="polite">
        {msgs.map((m) =>
          m.from === "user" ? (
            <div key={m.id} className="ml-8 self-end rounded-xl bg-brand-bg2 px-3 py-2 break-words whitespace-pre-line">
              {m.text}
            </div>
          ) : (
            <ReplyBubble key={m.id} reply={m.reply} doneNote={m.doneNote} onDone={(note) => finish(m.id, note)} />
          ),
        )}
      </div>
      <div className="flex shrink-0 gap-1.5 overflow-x-auto border-t border-stroke2 px-3 py-2">
        {suggestions.map((s) => {
          const label = typeof s === "string" ? s : s.label
          return (
            <button
              key={label}
              type="button"
              onClick={() => (typeof s === "string" ? ask(s) : s.onClick())}
              className="h-[36px] shrink-0 rounded-full border border-sapphire-stroke px-3 text-[12px] whitespace-nowrap text-sapphire-fg hover:bg-sapphire-tint"
            >
              {label}
            </button>
          )
        })}
      </div>
      {link !== null && (
        <form
          className="flex flex-col gap-1 border-t border-stroke2 px-3 pt-3"
          onSubmit={(e) => {
            e.preventDefault()
            addLink(link.trim())
          }}
        >
          <label htmlFor={`${id}-link`} className="text-[12px] font-semibold text-fg2">
            Document link
          </label>
          <div className="flex gap-2">
            <Input id={`${id}-link`} value={link} autoFocus onChange={(e) => setLink(e.target.value)} placeholder="https://" aria-invalid={!!linkError} className="min-w-0 flex-1" />
            <Button type="submit" variant="outline">
              Link
            </Button>
            <Button variant="ghost" onClick={() => setLink(null)}>
              Cancel
            </Button>
          </div>
          {linkError && (
            <span role="alert" className="text-[12px] text-err-fg">
              {linkError}
            </span>
          )}
        </form>
      )}
      <form
        className="flex shrink-0 items-end gap-1 border-t border-stroke2 p-3"
        onSubmit={(e) => {
          e.preventDefault()
          ask(q)
        }}
      >
        {onFile && (
          <>
            <input
              ref={fileRef}
              type="file"
              accept={FILE_TYPES}
              className="hidden"
              aria-label="Upload file"
              onChange={(e) => {
                const f = e.target.files?.[0]
                e.target.value = ""
                if (f) say(`Upload ${f.name}`, onFile(f))
              }}
            />
            <Button variant="ghost" size="icon-lg" aria-label="Upload file" title="Upload a file: PDF, image, Excel, Word, PowerPoint" onClick={() => fileRef.current?.click()}>
              <FileUp />
            </Button>
          </>
        )}
        {onLink && (
          <Button variant="ghost" size="icon-lg" aria-label="Link a document source" title="Link a document source" aria-expanded={link !== null} onClick={openLink}>
            <Link2 />
          </Button>
        )}
        <label className="sr-only" htmlFor={id}>
          {placeholder}
        </label>
        <textarea
          ref={textRef}
          id={id}
          value={q}
          onChange={(e) => setQ(e.target.value)}
          onKeyDown={(e) => {
            // Enter also confirms a word in Vietnamese input methods, so skip it while composing.
            if (e.key === "Enter" && !e.shiftKey && !e.nativeEvent.isComposing) {
              e.preventDefault()
              ask(q)
            }
          }}
          rows={2}
          placeholder={placeholder}
          className="hrm-field-input min-h-0 min-w-0 flex-1 resize-none py-2"
        />
        <Button type="submit" variant="outline" size="icon-lg" aria-label="Send" title="Send">
          <ArrowUp />
        </Button>
      </form>
    </section>
  )
}

function ReplyBubble({ reply: r, doneNote, onDone }: { reply: AssistantReply; doneNote?: string; onDone: (note: string | void) => void }) {
  const [off, setOff] = React.useState<number[]>([])
  const id = React.useId()
  const picked = r.pick ? r.pick.rows.map((_, i) => i).filter((i) => !off.includes(i)) : []
  return (
    <div className="mr-4 rounded-xl border border-sapphire-stroke bg-sapphire-tint px-3 py-2">
      <div className="mb-0.5 flex items-center gap-1 text-[12px] leading-4 font-semibold text-sapphire-fg">
        <Sparkles className="size-3" aria-hidden />
        AI suggestion
      </div>
      <div className="break-words whitespace-pre-line">{r.text}</div>
      {r.pick && (
        <div className="mt-2 overflow-x-auto rounded-lg border border-sapphire-stroke bg-bg1">
          <table className="w-full text-left text-[13px]">
            <thead>
              <tr className="border-b border-stroke2 text-[12px] text-fg3">
                <th className="w-8" />
                {r.pick.columns.map((c) => (
                  <th key={c} className="px-2 py-1.5 font-semibold">
                    {c}
                  </th>
                ))}
              </tr>
            </thead>
            <tbody>
              {r.pick.rows.map((row, i) => (
                <tr key={i} className="border-b border-stroke2 last:border-0">
                  <td className="pl-2">
                    <input
                      type="checkbox"
                      className="size-4 accent-[var(--brand)]"
                      aria-label={`Select ${row.cells[0]}`}
                      disabled={!!doneNote}
                      checked={!off.includes(i)}
                      onChange={(e) => setOff((o) => (e.target.checked ? o.filter((x) => x !== i) : [...o, i]))}
                    />
                  </td>
                  {row.cells.map((c, j) => (
                    <td key={j} className="px-2 py-1.5">
                      {c || <span className="text-warn-fg">{row.warn}</span>}
                      {j === 0 && row.hint && <div className="hrm-caption">{row.hint}</div>}
                    </td>
                  ))}
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
      {r.source && <div className="hrm-caption mt-1">Source: {r.source}</div>}
      {doneNote ? (
        <div className="hrm-caption mt-1.5 flex items-center gap-1">
          <Check className="size-3.5" aria-hidden />
          {doneNote}
        </div>
      ) : (
        <>
          {r.pick && (
            <Button size="sm" variant="outline" className="mt-2" disabled={!picked.length} onClick={() => onDone(r.pick!.onAdd(picked))}>
              {r.pick.addLabel}
            </Button>
          )}
          {r.choice && (
            <div className="mt-2">
              <label htmlFor={id} className="sr-only">
                {r.choice.label}
              </label>
              <select id={id} value="" className="hrm-field-input pr-7" onChange={(e) => e.target.value && onDone(r.choice!.onSelect(e.target.value))}>
                <option value="">{r.choice.label}</option>
                {r.choice.options.map((o) => (
                  <option key={o.value} value={o.value}>
                    {o.label}
                  </option>
                ))}
              </select>
            </div>
          )}
          {r.actions && r.actions.length > 0 && (
            <div className="mt-2 flex flex-wrap gap-2">
              {r.actions.map((a) => (
                <Button key={a.label} size="sm" variant={a.subtle ? "ghost" : "outline"} onClick={() => onDone(a.onClick())}>
                  {a.label}
                </Button>
              ))}
            </div>
          )}
        </>
      )}
    </div>
  )
}
