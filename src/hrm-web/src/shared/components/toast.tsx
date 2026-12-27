import * as React from "react"
import { CheckCircle2, Info, XCircle } from "lucide-react"

type ToastKind = "success" | "info" | "error"
type ToastItem = { id: number; kind: ToastKind; text: string }
type ToastFn = (text: string, kind?: ToastKind) => void

const ToastContext = React.createContext<ToastFn>(() => {})

/** Short notification in the top-right corner; hides after 4 seconds; aria-live region for screen readers. */
export function ToastProvider({ children }: { children: React.ReactNode }) {
  const [items, setItems] = React.useState<ToastItem[]>([])
  const push = React.useCallback<ToastFn>((text, kind = "success") => {
    const id = Date.now() + Math.random()
    setItems((x) => [...x, { id, kind, text }])
    window.setTimeout(() => setItems((x) => x.filter((t) => t.id !== id)), 4000)
  }, [])
  return (
    <ToastContext.Provider value={push}>
      {children}
      <div aria-live="polite" className="pointer-events-none fixed top-16 right-4 z-[60] flex w-[360px] max-w-[calc(100vw-2rem)] flex-col gap-2">
        {items.map((t) => {
          const Icon = t.kind === "success" ? CheckCircle2 : t.kind === "error" ? XCircle : Info
          return (
            <div key={t.id} className="pointer-events-auto flex items-start gap-2 rounded-xl border border-stroke2 bg-bg1 px-3 py-2 shadow-sh16">
              <Icon className={t.kind === "success" ? "mt-0.5 size-4 text-ok-fg" : t.kind === "error" ? "mt-0.5 size-4 text-err-fg" : "mt-0.5 size-4 text-sapphire-fg"} aria-hidden />
              <div>{t.text}</div>
            </div>
          )
        })}
      </div>
    </ToastContext.Provider>
  )
}

// eslint-disable-next-line react-refresh/only-export-components
export const useToast = () => React.useContext(ToastContext)
