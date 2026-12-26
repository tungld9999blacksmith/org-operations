import { DEMO_TODAY } from "@/config/demo-clock.config"
import type { OnbCase } from "@/modules/onboarding/mocks/case.data"
import { workingDaysBetween } from "@/shared/lib/dates"

/** Start date relative to the demo day: "Ngày mai", "Còn 5 ngày làm việc", "Hôm nay (D0)", "D+10". */
export function relativeStart(c: OnbCase): string {
  if (c.state === "huy") return "—"
  if (c.d0.getTime() === DEMO_TODAY.getTime()) return "Hôm nay (D0)"
  if (c.d0 < DEMO_TODAY) return `D+${workingDaysBetween(c.d0, DEMO_TODAY)}`
  const n = workingDaysBetween(DEMO_TODAY, c.d0)
  return n === 1 ? "Ngày mai" : `Còn ${n} ngày làm việc`
}
