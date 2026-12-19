import { createContext, useCallback, useContext, useEffect, useMemo, useState } from 'react'
import { apiRequest } from '../api/client'
import { signIn, signUp } from '../api/auth'
import { unauthorizedEvent } from '../api/client'
import { clearAccessToken, getAccessToken, saveAccessToken } from '../api/tokenStore'
import type { UserProfile } from '../types/api'

interface AuthContextValue {
  profile: UserProfile | null
  loading: boolean
  authenticate: (mode: 'login' | 'register', values: { displayName: string; email: string; password: string; confirmPassword: string }) => Promise<boolean>
  updateProfile: (displayName: string, email: string) => Promise<UserProfile>
  logout: () => void
}

const AuthContext = createContext<AuthContextValue | null>(null)

export function AuthProvider({ children }: { children: React.ReactNode }) {
  const [profile, setProfile] = useState<UserProfile | null>(null)
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    const handleUnauthorized = () => setProfile(null)
    window.addEventListener(unauthorizedEvent, handleUnauthorized)

    const token = getAccessToken()
    if (!token) {
      setLoading(false)
      return () => window.removeEventListener(unauthorizedEvent, handleUnauthorized)
    }

    apiRequest<UserProfile>('/api/users/me')
      .then(setProfile)
      .catch(() => setProfile(null))
      .finally(() => setLoading(false))

    return () => window.removeEventListener(unauthorizedEvent, handleUnauthorized)
  }, [])

  const authenticate = useCallback(async (mode: 'login' | 'register', values: { displayName: string; email: string; password: string; confirmPassword: string }) => {
    const response = mode === 'register'
      ? await signUp(values.displayName, values.email, values.password, values.confirmPassword)
      : await signIn(values.email, values.password)

    if (response.emailVerificationRequired) {
      clearAccessToken()
      setProfile(null)
      return true
    }

    if (mode === 'register') {
      saveAccessToken(response.accessToken)
      setProfile(response.user)
      return false
    }
    saveAccessToken(response.accessToken)
    setProfile(response.user)
    return false
  }, [])

  const updateProfile = useCallback(async (displayName: string, email: string) => {
    const updated = await apiRequest<UserProfile>('/api/users/me', {
      method: 'PUT',
      body: JSON.stringify({ displayName, email }),
    })
    setProfile(updated)
    return updated
  }, [])

  const logout = useCallback(() => {
    clearAccessToken()
    setProfile(null)
  }, [])

  const value = useMemo(() => ({ profile, loading, authenticate, updateProfile, logout }),
    [profile, loading, authenticate, updateProfile, logout])

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>
}

export function useAuth(): AuthContextValue {
  const context = useContext(AuthContext)
  if (!context) throw new Error('useAuth must be used inside AuthProvider')
  return context
}
