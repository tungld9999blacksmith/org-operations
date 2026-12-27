import { AUTO_FILL_THRESHOLD, REVIEW } from "@/modules/onboarding/mocks/review.data"
import { createStore } from "@/shared/lib/store"

export type DocReview = { vals: Record<string, string>; conf: Record<string, boolean>; accepted: boolean }
export type OriginalCheck = { matched?: boolean; returned?: boolean; diff?: string }

/** Review progress of the sample documents, kept across page changes. Keys are `caseId|docCode`. */
export const reviewStore = createStore<{
  docs: Record<string, DocReview>
  flags: Record<string, { value: string; note: string }>
  originals: Record<string, OriginalCheck>
}>({ docs: {}, flags: {}, originals: {} })

export const reviewKey = (caseId: string, code: string) => `${caseId}|${code}`

/** Fields at or above the threshold start filled in; the others start empty (BR-DOC-02). */
export function initialReview(caseId: string, code: string): DocReview {
  const doc = REVIEW[caseId].find((x) => x.code === code)!
  return { vals: Object.fromEntries(doc.fields.map((f) => [f.key, f.confidence >= AUTO_FILL_THRESHOLD ? f.value : ""])), conf: {}, accepted: false }
}
