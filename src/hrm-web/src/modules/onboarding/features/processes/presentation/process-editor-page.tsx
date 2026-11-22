import { useParams } from "react-router-dom"
import { FileX } from "lucide-react"

import { EmptyState } from "@/shared/components/primitives"
import { ProcessEditor } from "@/shared/process-engine/components/process-editor"
import { onboardingConfig } from "@/modules/onboarding/config/process.config"
import { onbProcessStore, updateOnbProcess } from "@/modules/onboarding/services/process.store"

/** P-ONB-03 Soạn process onboarding. */
export function OnbProcessEditorPage() {
  const { processId } = useParams()
  const p = onbProcessStore.useStore((all) => all.find((x) => x.id === processId))
  if (!p) return <EmptyState icon={FileX} title="Không tìm thấy process" />
  return <ProcessEditor cfg={onboardingConfig} process={p} update={(fn) => updateOnbProcess(p.id, fn)} />
}
