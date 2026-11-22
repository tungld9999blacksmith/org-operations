import { useSyncExternalStore } from "react"

/**
 * Store nhỏ cho dữ liệu mẫu của prototype (không backend).
 * Khi nối API thật: thay bằng TanStack Query (đã có trong package.json), giữ nguyên chữ ký hook ở page.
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
/** Id tạm cho dữ liệu mẫu. */
export const uid = (prefix: string) => `${prefix}-${(++seq).toString(36)}`
