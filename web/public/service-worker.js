self.addEventListener('push', event => {
  let payload = {}
  try {
    payload = event.data ? event.data.json() : {}
  } catch {
    payload = { body: event.data ? event.data.text() : '' }
  }

  const title = payload.title || 'ExpiraDa'
  const options = {
    body: payload.body || 'У вас нове сповіщення.',
    icon: '/expirada.svg',
    badge: '/expirada.svg',
    data: { url: payload.url || '/' },
  }
  event.waitUntil(self.registration.showNotification(title, options))
})

self.addEventListener('notificationclick', event => {
  event.notification.close()
  const requestedUrl = new URL(event.notification.data?.url || '/', self.location.origin)
  const targetUrl = requestedUrl.origin === self.location.origin ? requestedUrl : new URL('/', self.location.origin)

  event.waitUntil((async () => {
    const windows = await self.clients.matchAll({ type: 'window', includeUncontrolled: true })
    const appWindow = windows.find(client => new URL(client.url).origin === self.location.origin)
    if (appWindow) {
      await appWindow.navigate(targetUrl.href)
      await appWindow.focus()
      return
    }
    await self.clients.openWindow(targetUrl.href)
  })())
})
