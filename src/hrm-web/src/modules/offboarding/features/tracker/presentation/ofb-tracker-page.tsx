import { roleStore } from "@/config/roles.config"
import { JourneyTracker } from "@/shared/journey-tracker/journey-tracker"
import { ofbTrackerConfig } from "@/modules/offboarding/config/tracker.config"

/** P-OFB-08 Shared progress. The prototype only has data for OFB-2612-001. */
export function OfbTrackerPage() {
  const role = roleStore.useStore((r) => r.offboarding)
  return <JourneyTracker cfg={ofbTrackerConfig} role={role} />
}
