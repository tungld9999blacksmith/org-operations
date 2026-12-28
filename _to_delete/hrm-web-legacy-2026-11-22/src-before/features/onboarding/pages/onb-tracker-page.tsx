import { roleStore } from "@/app/roles"
import { JourneyTracker } from "@/features/tracker/journey-tracker"
import { onbTrackerConfig } from "@/features/onboarding/onboarding-tracker-config"

/** P-ONB-11 Shared tracking. The prototype only has data for ONB-2611-014; other caseId values use the same sample data. */
export function OnbTrackerPage() {
  const role = roleStore.useStore((r) => r.onboarding)
  return <JourneyTracker cfg={onbTrackerConfig} role={role} />
}
