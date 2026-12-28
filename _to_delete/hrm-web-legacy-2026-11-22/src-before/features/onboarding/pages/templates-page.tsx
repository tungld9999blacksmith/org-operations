import * as React from "react"
import { Plus } from "lucide-react"

import { Button } from "@/components/ui/button"
import { AiSuggestion, Page, PageHeader } from "@/components/hrm/primitives"
import { useToast } from "@/components/hrm/toast"

type Tpl = { name: string; scope: string; tasks: number; optional: number; version: string; from: string; inUse: number }
const TPL0: Tpl[] = [
  { name: "Technology Division · Hanoi", scope: "Development, Infrastructure, Quality Assurance · probation", tasks: 31, optional: 7, version: "v3", from: "01/10/2026", inUse: 3 },
  { name: "Office Division · Hanoi", scope: "Human Resources, Accounting, Administration", tasks: 27, optional: 6, version: "v2", from: "15/08/2026", inUse: 1 },
  { name: "Office Division · Ho Chi Minh City", scope: "Office departments in Ho Chi Minh City", tasks: 27, optional: 6, version: "v2", from: "15/08/2026", inUse: 1 },
  { name: "Operations · Hai Phong", scope: "Factory, shifts, personal protective equipment", tasks: 29, optional: 5, version: "v1", from: "01/06/2026", inUse: 1 },
  { name: "Intern", scope: "All divisions · 3-month internship", tasks: 14, optional: 3, version: "v1", from: "01/06/2026", inUse: 0 },
]

/** P-ONB-08 Onboarding templates (UC-ONB-01): editing a template creates a new version; running cases keep the old one (BR-ONB-02). */
export function TemplatesPage() {
  const toast = useToast()
  const [rows, setRows] = React.useState(TPL0)
  const [ai, setAi] = React.useState(true)
  const soon = () => toast("Prototype: the template editor has not been built yet.", "info")
  return (
    <Page>
      <PageHeader
        breadcrumb="Onboarding › Templates"
        title="Onboarding templates"
        description="A template generates the steps and tasks of a new process. Editing a template creates a new version; running cases keep the old version."
        actions={
          <Button onClick={soon}>
            <Plus />
            Create template
          </Button>
        }
      />
      {ai && (
        <AiSuggestion
          applyLabel="Add to template (creates version 4)"
          onApply={() => {
            setRows((r) => r.map((t, i) => (i === 0 ? { ...t, tasks: t.tasks + 1, version: "v4 (from 18/11/2026)" } : t)))
            setAi(false)
            toast("Created version 4 of the template Technology Division · Hanoi. Running cases keep the old version.")
          }}
          onDismiss={() => setAi(false)}
        >
          In 8 of the last 10 cases using the template "Technology Division · Hanoi" , HR manually added the task "Grant source repository access". Consider adding this task to the template, assigned to IT, due D-1.
        </AiSuggestion>
      )}
      <div className="overflow-x-auto rounded-xl border border-stroke2 bg-bg1">
        <table className="w-full min-w-[860px] text-left" aria-label="Onboarding templates">
          <thead>
            <tr className="border-b border-stroke2 text-[12px] text-fg3">
              {["Template", "Applies to", "Tasks", "Version", "Effective from", "Cases using it"].map((h) => (
                <th key={h} className="h-10 px-3 font-semibold">
                  {h}
                </th>
              ))}
            </tr>
          </thead>
          <tbody>
            {rows.map((t) => (
              <tr key={t.name} tabIndex={0} className="cursor-pointer border-b border-stroke2 last:border-0 hover:bg-bg3" onClick={soon} onKeyDown={(e) => e.key === "Enter" && soon()}>
                <td className="px-3 py-2 font-semibold">{t.name}</td>
                <td className="px-3 py-2">{t.scope}</td>
                <td className="px-3 py-2 tabular-nums">
                  {t.tasks} tasks
                  <div className="hrm-caption">
                    {t.tasks - t.optional} required · {t.optional} optional
                  </div>
                </td>
                <td className="px-3 py-2">{t.version}</td>
                <td className="px-3 py-2 tabular-nums">{t.from}</td>
                <td className="px-3 py-2 tabular-nums">{t.inUse}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </Page>
  )
}
