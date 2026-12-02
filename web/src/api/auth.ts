import type { AuthResponse } from '../types/api'
import { apiRequest } from './client'

export const signIn = (email: string, password: string): Promise<AuthResponse> =>
  apiRequest<AuthResponse>('/api/auth/login', {
    method: 'POST',
    body: JSON.stringify({ email, password }),
    authenticated: false,
  })

export const signUp = (
  displayName: string,
  email: string,
  password: string,
  confirmPassword: string,
): Promise<AuthResponse> =>
  apiRequest<AuthResponse>('/api/auth/register', {
    method: 'POST',
    body: JSON.stringify({ displayName, email, password, confirmPassword }),
    authenticated: false,
  })

export const verifyEmail = (email: string, code: string): Promise<void> =>
  apiRequest<void>('/api/auth/verify-email', {
    method: 'POST',
    body: JSON.stringify({ email, code }),
    authenticated: false,
  })

export const resendVerificationEmail = (email: string): Promise<void> =>
  apiRequest<void>('/api/auth/resend-verification', {
    method: 'POST',
    body: JSON.stringify({ email }),
    authenticated: false,
  })
