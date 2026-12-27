/**
 * API configuration. `VITE_API_MODE=mock` uses the sample data in `modules/<module>/mocks`;
 * `http` calls the backend `/api/v1` (dev: Vite proxy to hrm-api, see vite.config.ts).
 */
export const API_CONFIG = {
  baseUrl: import.meta.env.VITE_API_BASE_URL ?? "/api/v1",
  mode: (import.meta.env.VITE_API_MODE ?? "mock") as "mock" | "http",
  // Simulated caller for the backend DevHeader scheme. Only read in a dev build; production uses OIDC (ADR-016).
  devUser: import.meta.env.DEV && import.meta.env.VITE_DEV_USER_ID
    ? { id: import.meta.env.VITE_DEV_USER_ID, roles: import.meta.env.VITE_DEV_ROLES ?? "" }
    : null,
} as const
