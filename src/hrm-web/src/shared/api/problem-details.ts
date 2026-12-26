/** API errors following RFC 7807 + HRM extensions (hrm/onboarding/docs/api/README.md). */
export type Violation = { code: string; target?: string; message: string }

export type ProblemDetails = {
  type?: string
  title: string
  status: number
  detail?: string
  errorCode?: string
  traceId?: string
  errors?: Record<string, string[]>
  violations?: Violation[]
}

export class ApiError extends Error {
  readonly problem: ProblemDetails

  constructor(problem: ProblemDetails) {
    super(problem.detail ?? problem.title)
    this.name = "ApiError"
    this.problem = problem
  }

  get status() {
    return this.problem.status
  }

  get errorCode() {
    return this.problem.errorCode
  }
}
