import { http } from "@/shared/api/http-client"
import type { TemplatePageResponse, TemplateResponse, TemplateWriteBody } from "@/shared/api/generated/api-models"

/** listTemplates: templates with their latest version (ONB_HR only). */
export const listTemplates = (page = 1, pageSize = 50) =>
  http<TemplatePageResponse>(`/onboarding/templates?page=${page}&pageSize=${pageSize}`)

/** createTemplate: a new template at version 1. */
export const createTemplate = (body: TemplateWriteBody) =>
  http<TemplateResponse>("/onboarding/templates", { method: "POST", body })

/** updateTemplate: saves a new version; processes already created keep the old one (BR-ONB-02). */
export const updateTemplate = (templateId: number, body: TemplateWriteBody) =>
  http<TemplateResponse>(`/onboarding/templates/${templateId}`, { method: "PUT", body })

export type { StepPhase, TemplateResponse, TemplateStepWriteBody, TemplateWriteBody } from "@/shared/api/generated/api-models"
