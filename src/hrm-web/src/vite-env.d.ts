/// <reference types="vite/client" />

interface ImportMetaEnv {
  readonly VITE_API_BASE_URL?: string
  readonly VITE_API_MODE?: "mock" | "http"
  /** Development only: sent as X-Dev-User-Id / X-Dev-Roles to the backend DevHeader scheme. */
  readonly VITE_DEV_USER_ID?: string
  readonly VITE_DEV_ROLES?: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}
