import { roleStore } from "@/config/roles.config"
import { JourneyTracker } from "@/shared/journey-tracker/journey-tracker"
import { onbTrackerConfig } from "@/modules/onboarding/config/tracker.config"

/** P-ONB-11 Theo dõi chung. Prototype chỉ có dữ liệu ONB-2611-014; caseId khác dùng cùng dữ liệu mẫu. */
export function OnbTrackerPage() {
  const role = roleStore.useStore((r) => r.onboarding)
  return <JourneyTracker cfg={onbTrackerConfig} role={role} />
}
