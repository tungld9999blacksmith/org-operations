import { useMutation, useQuery, useQueryClient } from "@tanstack/react-query"

import { API_CONFIG } from "@/config/api.config"
import type { TemplateWriteBody } from "@/modules/onboarding/api/templates.api"
import { createTemplate, listTemplates, updateTemplate } from "@/modules/onboarding/api/templates.api"

const KEY = ["onboarding", "templates"] as const

/** Templates from the API. Disabled in mock mode: the page keeps its sample rows. */
export function useTemplatesQuery() {
  return useQuery({ queryKey: KEY, queryFn: () => listTemplates(), enabled: API_CONFIG.mode === "http" })
}

/** Creates a template, or a new version when `templateId` is given. */
export function useSaveTemplateMutation() {
  const client = useQueryClient()
  return useMutation({
    mutationFn: ({ templateId, body }: { templateId?: number; body: TemplateWriteBody }) =>
      templateId ? updateTemplate(templateId, body) : createTemplate(body),
    onSuccess: () => client.invalidateQueries({ queryKey: KEY }),
  })
}
