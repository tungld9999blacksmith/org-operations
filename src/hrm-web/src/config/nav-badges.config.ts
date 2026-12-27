import { createStore } from "@/shared/lib/store"

/** Counts shown next to sidebar items, keyed by route. Modules publish them; the shell only reads them. */
export const navBadgeStore = createStore<Record<string, number>>({})
