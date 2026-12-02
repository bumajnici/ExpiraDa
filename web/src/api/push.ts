import { apiRequest } from './client'

interface VapidPublicKeyResponse {
  publicKey: string
}

export async function getVapidPublicKey(): Promise<string> {
  const response = await apiRequest<VapidPublicKeyResponse>('/api/notifications/push/vapid-public-key', {
    authenticated: false,
  })
  return response.publicKey
}

export async function savePushSubscription(subscription: PushSubscription): Promise<void> {
  const value = subscription.toJSON()
  if (!value.endpoint || !value.keys?.p256dh || !value.keys.auth) {
    throw new Error('Браузер не повернув ключі push-підписки.')
  }

  await apiRequest<void>('/api/notifications/push/subscriptions', {
    method: 'POST',
    body: JSON.stringify({ endpoint: value.endpoint, keys: value.keys }),
  })
}

export async function deletePushSubscription(endpoint: string): Promise<void> {
  await apiRequest<void>(`/api/notifications/push/subscriptions?endpoint=${encodeURIComponent(endpoint)}`, {
    method: 'DELETE',
  })
}

export function decodeVapidPublicKey(value: string): ArrayBuffer {
  const padding = '='.repeat((4 - value.length % 4) % 4)
  const base64 = (value + padding).replace(/-/g, '+').replace(/_/g, '/')
  const binary = window.atob(base64)
  const bytes = new Uint8Array(binary.length)
  for (let index = 0; index < binary.length; index++) bytes[index] = binary.charCodeAt(index)
  return bytes.buffer
}
