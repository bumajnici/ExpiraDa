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

/** An intentionally user-facing message for a recoverable client-side condition. */
export class UserMessageError extends Error {
  constructor(message: string) {
    super(message)
    this.name = 'UserMessageError'
  }
}

/** Converts API and browser failures into concise messages suitable for the interface. */
export function getUserErrorMessage(error: unknown, fallback: string): string {
  if (error instanceof UserMessageError) return error.message
  if (!(error instanceof ApiError)) return fallback

  switch (error.code) {
    case 'email_not_verified':
      return 'Підтвердіть електронну пошту, щоб виконати цю дію.'
    case 'email_verification_failed':
      return error.status === 429
        ? error.message
        : 'Код підтвердження неправильний або вже не діє. Запросіть новий лист і спробуйте ще раз.'
    case 'email_delivery_unavailable':
      return 'Не вдалося надіслати лист зараз. Спробуйте ще раз пізніше.'
    case 'web_push_not_configured':
      return 'Push-сповіщення тимчасово недоступні. Спробуйте пізніше.'
    case 'push_subscription_conflict':
      return 'Цей браузер уже підключений до іншого акаунта. Вимкніть сповіщення в ньому або скористайтеся іншим браузером.'
  }

  if (error.status === 0) return 'Не вдалося з’єднатися із сервісом. Перевірте інтернет-з’єднання та спробуйте ще раз.'
  if (error.status === 429) return error.message
  if (error.status === 401) return 'Не вдалося увійти. Перевірте адресу електронної пошти та пароль.'
  if (error.status === 403) return 'У вас немає дозволу на цю дію.'
  if (error.status === 404) return 'Не вдалося знайти потрібні дані. Можливо, їх уже видалено.'
  if (error.status === 409) return 'Такі дані вже використовуються. Перевірте введену адресу або назву.'
  if (error.status === 400 || error.status === 422) return translateValidationError(error.message, fallback)
  if (error.status >= 500) return 'Сервіс тимчасово недоступний. Спробуйте ще раз трохи пізніше.'
  return fallback
}

function translateValidationError(message: string, fallback: string): string {
  const normalized = message.toLowerCase()
  if (normalized.includes('email') && (normalized.includes('valid') || normalized.includes('required'))) return 'Введіть коректну адресу електронної пошти.'
  if (normalized.includes('password') && normalized.includes('at least')) return 'Пароль має містити щонайменше 8 символів.'
  if (normalized.includes('password') && normalized.includes('required')) return 'Введіть пароль.'
  if (normalized.includes('password') && normalized.includes('confirmation')) return 'Новий пароль і підтвердження не збігаються.'
  if (normalized.includes('display name') || normalized.includes('container name')) return 'Перевірте ім’я або назву: заповніть поле й скоротіть текст, якщо він задовгий.'
  if (normalized.includes('verification code')) return 'Код підтвердження неправильний або вже не діє. Запросіть новий лист.'
  return fallback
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
    throw new ApiError(0, 'network_unavailable')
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
    const message = problem.detail || problem.title || `request_failed_${response.status}`
    throw new ApiError(response.status, message, problem.errors, problem.code)
  }

  if (response.status === 202 || response.status === 204 || response.status === 205) return undefined as T
  return await response.json() as T
}
