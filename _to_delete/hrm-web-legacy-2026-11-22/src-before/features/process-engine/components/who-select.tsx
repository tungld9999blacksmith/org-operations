import { User, Users } from "lucide-react"
import { cn } from "cn"

import { NativeSelect } from "@/components/ui/field"
import type { ProcessConfig } from "@/features/process-engine/config"
import type { Process } from "@/features/process-engine/types"

/** People/parties that can be assigned: the process people group, departments, members, managers. */
export function WhoSelect({
  cfg,
  process,
  value,
  onChange,
  id,
  label,
  className,
}: {
  cfg: ProcessConfig
  process: Process
  value: string
  onChange: (v: string) => void
  id: string
  label: string
  className?: string
}) {
  const managers = [...new Set(process.people.map((x) => x.manager).filter(Boolean))].filter((n) => !cfg.members.some((m) => m.name === n))
  const all = [cfg.peopleLabel, ...cfg.ownerDepts, ...cfg.members.map((m) => m.name), ...managers]
  return (
    <>
      <label htmlFor={id} className="sr-only">
        {label}
      </label>
      <NativeSelect id={id} value={value} onChange={(e) => onChange(e.target.value)} className={cn("h-8 w-auto max-w-[200px] text-[13px]", className)}>
        {!all.includes(value) && <option>{value}</option>}
        <optgroup label={cfg.peopleLabel}>
          <option>{cfg.peopleLabel}</option>
        </optgroup>
        <optgroup label="Department">
          {cfg.ownerDepts.map((d) => (
            <option key={d}>{d}</option>
          ))}
        </optgroup>
        <optgroup label="Supporting members">
          {cfg.members.map((m) => (
            <option key={m.name}>{m.name}</option>
          ))}
        </optgroup>
        {managers.length > 0 && (
          <optgroup label={`Manager of ${cfg.personNoun}`}>
            {managers.map((m) => (
              <option key={m}>{m}</option>
            ))}
          </optgroup>
        )}
      </NativeSelect>
    </>
  )
}

/** Assignee label: sapphire for supporting people/departments, violet for the process people group. */
export function WhoTag({ who, cfg }: { who: string; cfg: ProcessConfig }) {
  const group = who === cfg.peopleLabel
  const Icon = group || cfg.ownerDepts.includes(who) ? Users : User
  return (
    <span
      title={`Assignee: ${who}`}
      className={cn(
        "inline-flex h-5 items-center gap-1 rounded-full px-2 text-[12px] leading-4 font-semibold",
        group ? "bg-brand-bg2 text-brand-fg" : "bg-sapphire-tint text-sapphire-fg",
      )}
    >
      <Icon className="size-3" aria-hidden />
      {who}
    </span>
  )
}
