import { useSyncExternalStore } from "react"

/**
 * Small store for the prototype's sample data (no backend).
 * When connecting the real API: replace with TanStack Query (already in package.json) and keep the hook signatures used by pages.
 */
export function createStore<T>(initial: T) {
  let state = initial
  const listeners = new Set<() => void>()
  const get = () => state
  const set = (updater: (s: T) => T) => {
    state = updater(state)
    listeners.forEach((l) => l())
  }
  const subscribe = (l: () => void) => {
    listeners.add(l)
    return () => listeners.delete(l)
  }
  function useStore(): T
  function useStore<R>(selector: (s: T) => R): R
  function useStore<R>(selector?: (s: T) => R) {
    return useSyncExternalStore(subscribe, () => (selector ? selector(state) : state))
  }
  return { get, set, useStore }
}

let seq = 0
/** Temporary ID for sample data. */
export const uid = (prefix: string) => `${prefix}-${(++seq).toString(36)}`
