import * as React from "react"
import { useParams } from "react-router-dom"
import { FileX } from "lucide-react"

import { EmptyState, MessageBar } from "@/shared/components/primitives"
import { ApiError } from "@/shared/api/problem-details"
import type { Process } from "@/shared/process-engine/types"
import { ProcessEditor } from "@/shared/process-engine/components/process-editor"
import { onboardingConfig } from "@/modules/onboarding/config/process.config"
import { isHttpMode, useProcessQuery } from "@/modules/onboarding/hooks/use-processes"
import { openCasesFromProcess } from "@/modules/onboarding/services/case.store"
import { toProcess } from "@/modules/onboarding/services/process.mapper"
import { onbProcessStore, updateOnbProcess } from "@/modules/onboarding/services/process.store"

/** P-ONB-03 Onboarding process editor. */
export function OnbProcessEditorPage() {
  return isHttpMode ? <HttpEditor /> : <MockEditor />
}

function MockEditor() {
  const { processId } = useParams()
  const p = onbProcessStore.useStore((all) => all.find((x) => x.id === processId))
  if (!p) return <EmptyState icon={FileX} title="Process not found:" />
  return <ProcessEditor cfg={onboardingConfig} process={p} update={(fn) => updateOnbProcess(p.id, fn)} onPublished={openCasesFromProcess} />
}

/**
 * Loads the process from getProcess. The editor still edits a local copy: saving each change through the
 * step / people / prep-task operations is the next increment (FE-ONB-006-Q2), so the page says so.
 */
function HttpEditor() {
  const { processId } = useParams()
  const query = useProcessQuery(processId)

  if (query.isPending) return <EmptyState icon={FileX} title="Loading process…" />
  if (query.isError) {
    const notFound = query.error instanceof ApiError && query.error.status === 404
    return <EmptyState icon={FileX} title={notFound ? "Process not found:" : "Could not load the process. Reload the page to try again."} />
  }
  // Keyed by the server version so a refetch replaces the local copy.
  return <LocalEditor key={`${query.data.id}-${query.data.version}`} initial={toProcess(query.data)} />
}

function LocalEditor({ initial }: { initial: Process }) {
  const [local, setLocal] = React.useState(initial)
  return (
    <>
      <MessageBar intent="warning" className="mx-6 mt-4">
        Data loaded from the server. Changes on this screen are not saved to the server yet.
      </MessageBar>
      <ProcessEditor cfg={onboardingConfig} process={local} update={(fn) => setLocal(fn)} />
    </>
  )
}
