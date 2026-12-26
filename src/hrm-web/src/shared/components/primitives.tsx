import * as React from "react"
import { AlertTriangle, CheckCircle2, Info, Sparkles, XCircle, type LucideIcon } from "lucide-react"
import { cn } from "cn"

import { Button } from "@/shared/components/ui/button"
import { initials } from "@/shared/lib/dates"

/* ---------------- Page header ---------------- */
export function PageHeader({
  breadcrumb,
  title,
  description,
  actions,
}: {
  breadcrumb?: React.ReactNode
  title: React.ReactNode
  description?: React.ReactNode
  actions?: React.ReactNode
}) {
  return (
    <div className="flex flex-wrap items-end gap-4">
      <div className="min-w-0 flex-1">
        {breadcrumb && <nav className="hrm-caption mb-1 flex items-center gap-1">{breadcrumb}</nav>}
        <h1 className="hrm-title2">{title}</h1>
        {description && <p className="mt-1 max-w-[860px] text-fg2">{description}</p>}
      </div>
      {actions && <div className="flex flex-wrap items-center gap-2">{actions}</div>}
    </div>
  )
}

/** Trang nội dung: giới hạn bề rộng, khoảng cách giữa các vùng 24. */
export function Page({ className, children }: { className?: string; children: React.ReactNode }) {
  return <div className={cn("mx-auto flex w-full max-w-[1320px] flex-col gap-6 p-6", className)}>{children}</div>
}

/* ---------------- Card ---------------- */
export function Panel({
  title,
  actions,
  className,
  bodyClassName,
  children,
}: {
  title?: React.ReactNode
  actions?: React.ReactNode
  className?: string
  bodyClassName?: string
  children: React.ReactNode
}) {
  return (
    <section className={cn("rounded-xl border border-stroke2 bg-bg1", className)}>
      {(title || actions) && (
        <header className="flex items-center gap-2 border-b border-stroke2 px-4 py-3">
          <h2 className="hrm-subtitle2 min-w-0 flex-1">{title}</h2>
          {actions}
        </header>
      )}
      <div className={cn("p-4", bodyClassName)}>{children}</div>
    </section>
  )
}

/* ---------------- Message bar ---------------- */
const MSG: Record<"info" | "success" | "warning" | "error", [string, LucideIcon]> = {
  info: ["bg-sapphire-tint border-sapphire-stroke text-fg1 [&>svg]:text-sapphire-fg", Info],
  success: ["bg-ok-bg border-ok-bd text-fg1 [&>svg]:text-ok-fg", CheckCircle2],
  warning: ["bg-warn-bg border-warn-bd text-fg1 [&>svg]:text-warn-fg", AlertTriangle],
  error: ["bg-err-bg border-err-bd text-fg1 [&>svg]:text-err-fg", XCircle],
}
export function MessageBar({ intent = "info", children, className }: { intent?: keyof typeof MSG; children: React.ReactNode; className?: string }) {
  const [cls, Icon] = MSG[intent]
  return (
    <div role={intent === "error" ? "alert" : "status"} className={cn("flex items-start gap-2 rounded-lg border px-3 py-2", cls, className)}>
      <Icon className="mt-0.5 size-4 shrink-0" aria-hidden />
      <div className="min-w-0 flex-1">{children}</div>
    </div>
  )
}

/* ---------------- AI suggestion (BR-COM-02) ---------------- */
export function AiSuggestion({
  label = "Gợi ý của AI",
  children,
  meta,
  onApply,
  applyLabel = "Áp dụng",
  onDismiss,
  className,
}: {
  label?: React.ReactNode
  children: React.ReactNode
  meta?: React.ReactNode
  onApply?: () => void
  applyLabel?: string
  onDismiss?: () => void
  className?: string
}) {
  return (
    <div className={cn("rounded-xl border border-sapphire-stroke bg-sapphire-tint p-3 text-fg1", className)}>
      <div className="mb-1 flex items-center gap-1 text-[12px] leading-4 font-semibold text-sapphire-fg">
        <Sparkles className="size-3.5" aria-hidden />
        {label}
      </div>
      <div className="whitespace-pre-line">{children}</div>
      {meta && <div className="hrm-caption mt-1">{meta}</div>}
      {(onApply || onDismiss) && (
        <div className="mt-2 flex gap-2">
          {onApply && (
            <Button variant="outline" size="sm" onClick={onApply}>
              {applyLabel}
            </Button>
          )}
          {onDismiss && (
            <Button variant="ghost" size="sm" onClick={onDismiss}>
              Bỏ qua
            </Button>
          )}
        </div>
      )}
    </div>
  )
}

/* ---------------- Segmented filter ---------------- */
export function Segmented<T extends string>({
  value,
  onChange,
  options,
  label,
}: {
  value: T
  onChange: (v: T) => void
  options: { value: T; label: React.ReactNode }[]
  label: string
}) {
  return (
    <div role="group" aria-label={label} className="inline-flex overflow-hidden rounded-lg border border-stroke1 bg-bg1">
      {options.map((o, i) => (
        <button
          key={o.value}
          type="button"
          aria-pressed={o.value === value}
          onClick={() => onChange(o.value)}
          className={cn(
            "h-[36px] px-3 whitespace-nowrap hover:bg-bg3",
            i > 0 && "border-l border-stroke1",
            o.value === value && "bg-brand-bg2 font-semibold text-brand-fg hover:bg-brand-bg2",
          )}
        >
          {o.label}
        </button>
      ))}
    </div>
  )
}

/* ---------------- Tabs (gạch chân violet) ---------------- */
export function TabBar<T extends string>({
  value,
  onChange,
  tabs,
  label,
}: {
  value: T
  onChange: (v: T) => void
  tabs: { value: T; label: React.ReactNode }[]
  label: string
}) {
  return (
    <div role="tablist" aria-label={label} className="flex gap-1 border-b border-stroke2">
      {tabs.map((t) => (
        <button
          key={t.value}
          role="tab"
          type="button"
          aria-selected={t.value === value}
          onClick={() => onChange(t.value)}
          className={cn(
            "-mb-px h-[36px] border-b-2 border-transparent px-3 text-fg2 hover:text-fg1",
            t.value === value && "border-brand font-semibold text-fg1",
          )}
        >
          {t.label}
        </button>
      ))}
    </div>
  )
}

/* ---------------- Avatar ---------------- */
export function Avatar({ name, size = 32, className }: { name: string; size?: number; className?: string }) {
  return (
    <span
      title={name}
      style={{ width: size, height: size, fontSize: size < 30 ? 11 : 12 }}
      className={cn("inline-flex shrink-0 items-center justify-center rounded-full bg-brand-bg2 font-semibold text-brand-pressed", className)}
    >
      {initials(name || "?")}
    </span>
  )
}

/* ---------------- Empty state ---------------- */
export function EmptyState({ icon: Icon, title, children }: { icon: LucideIcon; title: string; children?: React.ReactNode }) {
  return (
    <div className="flex flex-col items-center gap-1 px-4 py-10 text-center">
      <Icon className="mb-1 size-6 text-fg3" aria-hidden />
      <div className="hrm-subtitle2">{title}</div>
      {children && <div className="text-fg3">{children}</div>}
    </div>
  )
}

/* ---------------- Progress ---------------- */
export function ProgressBar({ value, label, className }: { value: number; label: string; className?: string }) {
  return (
    <div role="progressbar" aria-label={label} aria-valuenow={Math.round(value)} aria-valuemin={0} aria-valuemax={100} className={cn("h-1.5 w-full overflow-hidden rounded-full bg-bg4", className)}>
      <div className="h-full rounded-full bg-brand" style={{ width: `${Math.min(100, Math.max(0, value))}%` }} />
    </div>
  )
}

/* ---------------- Key/value list ---------------- */
export function KeyValue({ items, className }: { items: [React.ReactNode, React.ReactNode][]; className?: string }) {
  return (
    <dl className={cn("grid grid-cols-[minmax(110px,auto)_1fr] gap-x-4 gap-y-1.5", className)}>
      {items.map(([k, v], i) => (
        <React.Fragment key={i}>
          <dt className="text-fg3">{k}</dt>
          <dd className="min-w-0">{v}</dd>
        </React.Fragment>
      ))}
    </dl>
  )
}

/* ---------------- Section label ---------------- */
export function SectionLabel({ children }: { children: React.ReactNode }) {
  return <div className="text-[12px] leading-4 font-semibold tracking-wide text-fg3 uppercase">{children}</div>
}
