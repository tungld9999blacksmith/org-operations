import { useParams } from "react-router-dom"
import { FileX } from "lucide-react"

import { EmptyState } from "@/components/hrm/primitives"
import { ProcessEditor } from "@/features/process-engine/components/process-editor"
import { onboardingConfig } from "@/features/onboarding/onboarding-config"
import { onbProcessStore, updateOnbProcess } from "@/features/onboarding/onboarding-store"

/** P-ONB-03 Soạn process onboarding. */
export function OnbProcessEditorPage() {
  const { processId } = useParams()
  const p = onbProcessStore.useStore((all) => all.find((x) => x.id === processId))
  if (!p) return <EmptyState icon={FileX} title="Không tìm thấy process" />
  return <ProcessEditor cfg={onboardingConfig} process={p} update={(fn) => updateOnbProcess(p.id, fn)} />
}
