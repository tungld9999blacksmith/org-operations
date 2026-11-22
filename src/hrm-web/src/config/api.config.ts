/**
 * Cấu hình API. `VITE_API_MODE=mock` dùng dữ liệu mẫu trong `modules/<module>/mocks`;
 * `http` gọi backend `/api/v1` (dev: Vite proxy tới hrm-api, xem vite.config.ts).
 */
export const API_CONFIG = {
  baseUrl: import.meta.env.VITE_API_BASE_URL ?? "/api/v1",
  mode: (import.meta.env.VITE_API_MODE ?? "mock") as "mock" | "http",
} as const
