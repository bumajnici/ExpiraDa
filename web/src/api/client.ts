import { clearAccessToken, getAccessToken } from './tokenStore'
import type { ProblemDetails } from '../types/api'

const apiBaseUrl = (import.meta.env.VITE_API_BASE_URL || 'http://localhost:8080').replace(/\/+$/, '')
export const unauthorizedEvent = 'expirada:unauthorized'

export class ApiError extends Error {
  readonly status: number
  readonly code?: string
  readonly errors?: Record<string, string[]>

  constructor(status: number, message: string, errors?: Record<string, string[]>, code?: string) {
    super(message)
    this.name = 'ApiError'
    this.status = status
    this.code = code
    this.errors = errors
  }
}

interface ApiRequestOptions extends RequestInit {
  authenticated?: boolean
}

export async function apiRequest<T>(path: string, options: ApiRequestOptions = {}): Promise<T> {
  const { authenticated = true, headers: suppliedHeaders, ...requestOptions } = options
  const headers = new Headers(suppliedHeaders)
  if (requestOptions.body && !headers.has('Content-Type')) headers.set('Content-Type', 'application/json')

  const token = authenticated ? getAccessToken() : null
  if (token) headers.set('Authorization', `Bearer ${token}`)

  let response: Response
  try {
    response = await fetch(`${apiBaseUrl}${path}`, { ...requestOptions, headers })
  } catch {
    throw new ApiError(0, 'Не вдалося з’єднатися з API. Перевірте, чи запущений бекенд.')
  }

  if (response.status === 401) {
    clearAccessToken()
    window.dispatchEvent(new Event(unauthorizedEvent))
  }

  if (response.status === 429) {
    const retryAfter = response.headers.get('Retry-After')
    throw new ApiError(429, retryAfter
      ? `Забагато спроб. Спробуйте ще раз приблизно за ${retryAfter} секунд.`
      : 'Забагато спроб. Зачекайте перед повторною спробою.')
  }

  if (!response.ok) {
    const problem = await response.json().catch(() => ({})) as ProblemDetails
    const validationMessages = Object.values(problem.errors ?? {}).flat()
    const message = validationMessages.length
      ? validationMessages.join(' ')
      : problem.detail || problem.title || `Запит завершився помилкою (${response.status}).`
    throw new ApiError(response.status, message, problem.errors, problem.code)
  }

  if (response.status === 202 || response.status === 204 || response.status === 205) return undefined as T
  return await response.json() as T
}
