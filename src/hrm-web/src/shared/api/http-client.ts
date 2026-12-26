import { API_CONFIG } from "@/config/api.config"
import { ApiError, type ProblemDetails } from "@/shared/api/problem-details"

type RequestOptions = Omit<RequestInit, "body"> & { body?: unknown; idempotencyKey?: string }

/**
 * Client HTTP dùng chung cho mọi module. Module gọi qua `modules/<module>/api/*.api.ts`,
 * không gọi fetch trực tiếp trong component. Token Bearer thêm khi có OIDC (ADR-016).
 */
export async function http<T>(path: string, options: RequestOptions = {}): Promise<T> {
  const { body, idempotencyKey, headers, ...rest } = options
  const response = await fetch(`${API_CONFIG.baseUrl}${path}`, {
    ...rest,
    headers: {
      Accept: "application/json",
      ...(body !== undefined ? { "Content-Type": "application/json" } : {}),
      ...(idempotencyKey ? { "Idempotency-Key": idempotencyKey } : {}),
      // Dev only: lets a local backend with Authentication:DevHeader:Enabled identify the caller.
      ...(API_CONFIG.devUser ? { "X-Dev-User-Id": API_CONFIG.devUser.id, "X-Dev-Roles": API_CONFIG.devUser.roles } : {}),
      ...headers,
    },
    body: body !== undefined ? JSON.stringify(body) : undefined,
  })

  if (!response.ok) {
    const problem = (await response.json().catch(() => null)) as ProblemDetails | null
    throw new ApiError(problem ?? { title: response.statusText, status: response.status })
  }

  return response.status === 204 ? (undefined as T) : ((await response.json()) as T)
}
