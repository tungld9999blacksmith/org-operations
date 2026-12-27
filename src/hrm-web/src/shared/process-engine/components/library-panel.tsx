import * as React from "react"
import { ChevronDown, Sparkles, Upload } from "lucide-react"
import { cn } from "cn"

import { Button } from "@/shared/components/ui/button"
import { Dialog, DialogContent, DialogDescription, DialogHeader, DialogTitle } from "@/shared/components/ui/dialog"
import { useToast } from "@/shared/components/toast"
import { sortedSteps } from "@/shared/process-engine/engine"
import type { ExportedItem, Process } from "@/shared/process-engine/types"

/** Imported documents (source, step where used) and exported documents (creator, with or without AI) — F-ONB-22, BR-ONB-19. */
export function LibraryPanel({ process: p, onImport, onAttach }: { process: Process; onImport: (name: string) => void; onAttach: (stepId: string, docId: string) => void }) {
  const toast = useToast()
  const [open, setOpen] = React.useState(true)
  const [tab, setTab] = React.useState<"imp" | "exp">("imp")
  const [view, setView] = React.useState<ExportedItem | null>(null)
  const fileRef = React.useRef<HTMLInputElement>(null)
  const usedIn = (id: string) => p.steps.filter((s) => s.docs.includes(id)).length + p.prep.filter((c) => c.docs.includes(id)).length

  return (
    <section className={cn("flex flex-col rounded-xl border border-stroke2 bg-bg1", open && "min-h-0 basis-1/3")} aria-label="Documents">
      <div className="flex items-center border-b border-stroke2 px-2">
        <div role="tablist" aria-label="Document type" className="flex flex-1">
          {(
            [
              ["imp", "Imported", p.library.length],
              ["exp", "Exported", p.exported.length],
            ] as const
          ).map(([k, label, n]) => (
            <button
              key={k}
              type="button"
              role="tab"
              aria-selected={tab === k}
              onClick={() => {
                setTab(k)
                setOpen(true)
              }}
              className={cn("-mb-px flex h-[36px] items-center gap-1.5 border-b-2 border-transparent px-2", tab === k && "border-brand font-semibold")}
            >
              {label}
              <span className="rounded-full bg-bg4 px-1.5 text-[12px] tabular-nums">{n}</span>
            </button>
          ))}
        </div>
        <Button variant="ghost" size="icon-sm" aria-expanded={open} aria-label={open ? "Collapse documents" : "Expand documents"} onClick={() => setOpen(!open)}>
          <ChevronDown className={cn("transition-transform", open && "rotate-180")} />
        </Button>
      </div>
      {open && (
        <div className="min-h-0 flex-1 overflow-y-auto p-2" role="tabpanel">
          {tab === "imp" ? (
            <ul className="flex flex-col">
              {p.library.map((l) => (
                <li key={l.id} className="flex items-center gap-2 rounded-lg px-2 py-1.5 hover:bg-bg3">
                  <span className="flex size-8 shrink-0 items-center justify-center rounded-sm bg-bg4 text-[10px] font-semibold text-fg2">{l.type}</span>
                  <span className="min-w-0 flex-1">
                    <span className="block truncate text-[13px]">{l.name}</span>
                    <span className="hrm-caption block truncate">
                      {l.source}
                      {usedIn(l.id) ? ` · used in ${usedIn(l.id)} ${usedIn(l.id) === 1 ? "step" : "steps"}` : ""}
                    </span>
                  </span>
                  <select
                    aria-label={`Attach ${l.name} to step`}
                    title="Attach to step"
                    value=""
                    className="hrm-field-input w-[88px] shrink-0 pr-6 text-[12px]"
                    onChange={(e) => {
                      const s = p.steps.find((x) => x.id === e.target.value)
                      if (!s) return
                      onAttach(s.id, l.id)
                      toast(`Attached to "${s.title}".`, "info")
                    }}
                  >
                    <option value="">+ Attach</option>
                    {sortedSteps(p)
                      .filter((s) => s.kind !== "people" && !s.docs.includes(l.id))
                      .map((s) => (
                        <option key={s.id} value={s.id}>
                          {s.title}
                        </option>
                      ))}
                  </select>
                </li>
              ))}
              <li className="px-2 pt-2">
                <input
                  ref={fileRef}
                  type="file"
                  className="sr-only"
                  aria-label="Upload document"
                  onChange={(e) => {
                    const f = e.target.files?.[0]
                    e.target.value = ""
                    if (f) {
                      onImport(f.name)
                      toast(`Added ${f.name} to imported documents.`)
                    }
                  }}
                />
                <Button variant="ghost" size="sm" onClick={() => fileRef.current?.click()}>
                  <Upload />
                  Upload document
                </Button>
              </li>
            </ul>
          ) : p.exported.length === 0 ? (
            <p className="hrm-caption p-2">No documents have been created yet. Tickets, emails and AI drafts appear here after they are sent or applied.</p>
          ) : (
            <ul className="flex flex-col">
              {p.exported.map((e) => (
                <li key={e.id}>
                  <button type="button" onClick={() => setView(e)} className="flex w-full items-center gap-2 rounded-lg px-2 py-1.5 text-left hover:bg-bg3">
                    <span className={cn("flex size-8 shrink-0 items-center justify-center rounded-sm text-[10px] font-semibold", e.ai ? "bg-sapphire-tint text-sapphire-fg" : "bg-bg4 text-fg2")}>{e.type}</span>
                    <span className="min-w-0 flex-1">
                      <span className="block truncate text-[13px]">{e.name}</span>
                      <span className="hrm-caption flex items-center gap-1 truncate">
                        {e.ai && <Sparkles className="size-3 text-sapphire-fg" aria-label="With AI" />}
                        {e.by}
                      </span>
                      <span className="hrm-caption block truncate">
                        {e.at}
                        {p.steps.some((s) => s.id === e.stepId) ? ` · ${p.steps.find((s) => s.id === e.stepId)!.title}` : ""}
                      </span>
                    </span>
                  </button>
                </li>
              ))}
            </ul>
          )}
        </div>
      )}
      <Dialog open={!!view} onOpenChange={(o) => !o && setView(null)}>
        <DialogContent className="sm:max-w-xl">
          <DialogHeader>
            <DialogTitle>{view?.name}</DialogTitle>
            <DialogDescription>
              {view?.by} · {view?.at}
              {view?.ai ? " · contains AI content" : ""}
            </DialogDescription>
          </DialogHeader>
          <pre className="max-h-[60vh] overflow-y-auto rounded-lg bg-bg2 p-3 font-sans whitespace-pre-wrap">{view?.body}</pre>
        </DialogContent>
      </Dialog>
    </section>
  )
}

