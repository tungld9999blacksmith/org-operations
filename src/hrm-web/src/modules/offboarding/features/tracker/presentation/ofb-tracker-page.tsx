import { roleStore } from "@/config/roles.config"
import { JourneyTracker } from "@/shared/journey-tracker/journey-tracker"
import { ofbTrackerConfig } from "@/modules/offboarding/config/tracker.config"

/** P-OFB-08 Tiến độ chung. Prototype chỉ có dữ liệu OFB-2612-001. */
export function OfbTrackerPage() {
  const role = roleStore.useStore((r) => r.offboarding)
  return <JourneyTracker cfg={ofbTrackerConfig} role={role} />
}
