const tokenKey = 'expirada.accessToken'

export const getAccessToken = (): string | null => localStorage.getItem(tokenKey)

export const saveAccessToken = (token: string): void => localStorage.setItem(tokenKey, token)

export const clearAccessToken = (): void => localStorage.removeItem(tokenKey)
