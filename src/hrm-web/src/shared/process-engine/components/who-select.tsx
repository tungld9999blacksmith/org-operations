import { User, Users } from "lucide-react"
import { cn } from "cn"

import { NativeSelect } from "@/shared/components/ui/field"
import type { ProcessConfig } from "@/shared/process-engine/config"
import type { Process } from "@/shared/process-engine/types"

/** Danh sách người/bên có thể được giao: nhóm người của process, phòng ban, thành viên, quản lý. */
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
        <optgroup label="Phòng ban">
          {cfg.ownerDepts.map((d) => (
            <option key={d}>{d}</option>
          ))}
        </optgroup>
        <optgroup label="Thành viên hỗ trợ">
          {cfg.members.map((m) => (
            <option key={m.name}>{m.name}</option>
          ))}
        </optgroup>
        {managers.length > 0 && (
          <optgroup label={`Quản lý của ${cfg.personNoun}`}>
            {managers.map((m) => (
              <option key={m}>{m}</option>
            ))}
          </optgroup>
        )}
      </NativeSelect>
    </>
  )
}

/** Nhãn người thực hiện: sapphire cho người/phòng hỗ trợ, violet cho nhóm người của process. */
export function WhoTag({ who, cfg }: { who: string; cfg: ProcessConfig }) {
  const group = who === cfg.peopleLabel
  const Icon = group || cfg.ownerDepts.includes(who) ? Users : User
  return (
    <span
      title={`Người thực hiện: ${who}`}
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
