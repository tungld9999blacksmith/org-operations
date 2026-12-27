import type { LucideIcon } from "lucide-react"
import { cn } from "cn"

export type BadgeTone = "draft" | "pending" | "processing" | "approved" | "done" | "rejected" | "overdue" | "returned" | "new" | "ai"

const TONE: Record<BadgeTone, string> = {
  draft: "bg-bg4 text-fg1 border-stroke1",
  pending: "bg-warn-bg text-warn-fg border-warn-bd",
  processing: "bg-sapphire-tint text-sapphire-fg border-sapphire-stroke",
  approved: "bg-ok-bg text-ok-fg border-ok-bd",
  done: "bg-ok-bg text-ok-fg border-ok-bd",
  rejected: "bg-err-bg text-err-fg border-err-bd",
  overdue: "bg-err-bg text-err-fg border-err-bd",
  returned: "bg-warn-bg text-warn-fg border-warn-bd",
  new: "bg-bg1 text-fg2 border-stroke1",
  ai: "bg-sapphire-tint text-sapphire-fg border-sapphire-stroke",
}

type StatusBadgeProps = { tone: BadgeTone; icon?: LucideIcon; children: React.ReactNode; className?: string }

/** Status badge: always has an icon and text, never conveys state by color alone. */
export function StatusBadge({ tone, icon: Icon, children, className }: StatusBadgeProps) {
  return (
    <span
      className={cn(
        "inline-flex h-6 shrink-0 items-center gap-1 rounded-sm border px-2 text-[12px] leading-4 font-semibold whitespace-nowrap",
        TONE[tone],
        className,
      )}
    >
      {Icon && <Icon className="size-3.5" aria-hidden />}
      {children}
    </span>
  )
}

/** Neutral secondary tag, for example "Different per person". */
export function Tag({ icon: Icon, children, className }: { icon?: LucideIcon; children: React.ReactNode; className?: string }) {
  return (
    <span className={cn("inline-flex h-6 items-center gap-1 rounded-sm bg-bg3 px-2 text-[12px] leading-4 text-fg2", className)}>
      {Icon && <Icon className="size-3.5" aria-hidden />}
      {children}
    </span>
  )
}
