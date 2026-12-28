import { roleStore } from "@/app/roles"
import { JourneyTracker } from "@/features/tracker/journey-tracker"
import { ofbTrackerConfig } from "@/features/offboarding/offboarding-tracker-config"

/** P-OFB-08 Shared progress. The prototype only has data for OFB-2612-001. */
export function OfbTrackerPage() {
  const role = roleStore.useStore((r) => r.offboarding)
  return <JourneyTracker cfg={ofbTrackerConfig} role={role} />
}
