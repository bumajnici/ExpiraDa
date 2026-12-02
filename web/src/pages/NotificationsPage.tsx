import { useCallback, useEffect, useState, type FormEvent } from 'react'
import { apiRequest, getUserErrorMessage, UserMessageError } from '../api/client'
import { decodeVapidPublicKey, deletePushSubscription, getVapidPublicKey, savePushSubscription } from '../api/push'
import type { NotificationLog, NotificationSettings } from '../types/api'

export function NotificationsPage() {
  const [settings, setSettings] = useState<NotificationSettings | null>(null)
  const [history, setHistory] = useState<NotificationLog[]>([])
  const [message, setMessage] = useState('')
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)
  const [pushSupported, setPushSupported] = useState<boolean | null>(null)
  const [browserPushSubscription, setBrowserPushSubscription] = useState<PushSubscription | null>(null)

  const loadHistory = useCallback(async () => setHistory(await apiRequest<NotificationLog[]>('/api/notifications/history?take=30')), [])

  useEffect(() => {
    Promise.all([
      apiRequest<NotificationSettings>('/api/notifications/settings'),
      apiRequest<NotificationLog[]>('/api/notifications/history?take=30'),
    ]).then(([nextSettings, nextHistory]) => { setSettings(nextSettings); setHistory(nextHistory) })
      .catch(caught => setError(getUserErrorMessage(caught, 'Не вдалося завантажити сповіщення. Перевірте з’єднання та спробуйте ще раз.')))
  }, [])

  useEffect(() => {
    let active = true
    async function inspectBrowserPush() {
      const supported = 'serviceWorker' in navigator && 'PushManager' in window && 'Notification' in window
      if (!supported) {
        if (active) setPushSupported(false)
        return
      }

      try {
        const registration = await navigator.serviceWorker.register('/service-worker.js')
        const subscription = await registration.pushManager.getSubscription()
        if (active) {
          setPushSupported(true)
          setBrowserPushSubscription(subscription)
        }
      } catch {
        if (active) setPushSupported(false)
      }
    }

    void inspectBrowserPush()
    return () => { active = false }
  }, [])

  async function toggleWebPush(enabled: boolean) {
    if (!settings) return
    setBusy(true); setError(''); setMessage('')
    try {
      if (enabled) {
        if (!('serviceWorker' in navigator) || !('PushManager' in window) || !('Notification' in window)) {
          throw new UserMessageError('Цей браузер не підтримує push-сповіщення. Спробуйте відкрити сайт в іншому браузері.')
        }
        let permission = Notification.permission
        if (permission === 'denied') {
          throw new UserMessageError('Сповіщення для цього сайту заблоковані. Дозвольте їх у налаштуваннях браузера та спробуйте знову.')
        }
        if (permission !== 'granted') permission = await Notification.requestPermission()
        if (permission !== 'granted') throw new UserMessageError('Щоб отримувати push-сповіщення, дозвольте їх показ у браузері.')

        const registration = await navigator.serviceWorker.register('/service-worker.js')
        let subscription = await registration.pushManager.getSubscription()
        if (!subscription) {
          const publicKey = await getVapidPublicKey()
          subscription = await registration.pushManager.subscribe({
            userVisibleOnly: true,
            applicationServerKey: decodeVapidPublicKey(publicKey),
          })
        }
        await savePushSubscription(subscription)
        const updated = await apiRequest<NotificationSettings>('/api/notifications/settings', {
          method: 'PUT',
          body: JSON.stringify({ ...settings, webPushEnabled: true }),
        })
        setBrowserPushSubscription(subscription)
        setSettings(updated)
        setMessage('Web Push увімкнено для цього браузера.')
      } else {
        const registration = await navigator.serviceWorker.getRegistration('/')
        const subscription = await registration?.pushManager.getSubscription()
        if (subscription) {
          await deletePushSubscription(subscription.endpoint)
          await subscription.unsubscribe()
        }
        const updated = await apiRequest<NotificationSettings>('/api/notifications/settings', {
          method: 'PUT',
          body: JSON.stringify({ ...settings, webPushEnabled: false }),
        })
        setBrowserPushSubscription(null)
        setSettings(updated)
        setMessage('Web Push вимкнено.')
      }
    } catch (caught) {
      setError(getUserErrorMessage(caught, 'Не вдалося підключити push-сповіщення. Перевірте дозвіл браузера та спробуйте ще раз.'))
    } finally { setBusy(false) }
  }

  async function saveSettings(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    if (!settings) return
    setBusy(true); setError(''); setMessage('')
    try {
      const updated = await apiRequest<NotificationSettings>('/api/notifications/settings', { method: 'PUT', body: JSON.stringify({
        webPushEnabled: settings.webPushEnabled, emailEnabled: settings.emailEnabled,
        firstWarningDaysBefore: settings.firstWarningDaysBefore, repeatExpiredIntervalDays: settings.repeatExpiredIntervalDays,
      }) })
      setSettings(updated); setMessage('Налаштування збережено.')
    } catch (caught) { setError(getUserErrorMessage(caught, 'Не вдалося зберегти налаштування. Спробуйте ще раз.')) }
    finally { setBusy(false) }
  }

  async function runAction(path: string, success: (result: unknown) => string) {
    setBusy(true); setError(''); setMessage('')
    try {
      const result = await apiRequest<unknown>(path, { method: 'POST' })
      setMessage(success(result))
      await loadHistory()
    } catch (caught) { setError(getUserErrorMessage(caught, 'Не вдалося виконати дію. Спробуйте ще раз.')) }
    finally { setBusy(false) }
  }

  async function markRead(id: string) {
    try {
      await apiRequest<void>(`/api/notifications/${id}/read`, { method: 'POST' })
      setHistory(current => current.map(log => log.id === id ? { ...log, isRead: true } : log))
    } catch (caught) { setError(getUserErrorMessage(caught, 'Не вдалося оновити сповіщення. Спробуйте ще раз.')) }
  }

  return <div className="page-grid">
    <section className="page-heading"><div><span className="eyebrow">Завжди вчасно</span><h1>Сповіщення</h1><p className="muted">Оберіть канали й налаштуйте нагадування про терміни.</p></div><button className="button button-primary" disabled={busy} onClick={() => runAction('/api/notifications/check-now', result => `Перевірку завершено. Створено сповіщень: ${result}.`)}>Перевірити зараз<span>↻</span></button></section>
    {error && <div className="alert alert-error" role="alert">{error}</div>}{message && <div className="alert alert-success" role="status">{message}</div>}
    <section className="notifications-layout">
      <form className="panel settings-panel" onSubmit={saveSettings}>
        <div className="panel-heading"><div><span className="eyebrow">Ваші уподобання</span><h2>Канали та правила</h2></div><span className="settings-icon">⌁</span></div>
        {settings ? <>
          <label className="toggle-row"><span className="toggle-copy"><strong>Web Push</strong><small>{pushSupported === false ? 'Браузер або з’єднання не підтримує push' : browserPushSubscription ? 'Цей браузер підписаний на сповіщення' : 'Сповіщення у підтримуваних браузерах'}</small></span><input type="checkbox" checked={settings.webPushEnabled} disabled={busy || (pushSupported === false && !settings.webPushEnabled)} onChange={event => { void toggleWebPush(event.target.checked) }} /></label>
          {settings.webPushEnabled && pushSupported && !browserPushSubscription && <button type="button" className="push-connect-button" disabled={busy} onClick={() => { void toggleWebPush(true) }}>Підключити цей браузер</button>}
          <label className="toggle-row"><span className="toggle-copy"><strong>Email</strong><small>Надсилання на вашу пошту</small></span><input type="checkbox" checked={settings.emailEnabled} onChange={event => setSettings({ ...settings, emailEnabled: event.target.checked })} /></label>
          <div className="settings-divider" />
          <div className="form-grid settings-numbers">
            <label>Перше попередження, днів<input type="number" min="1" value={settings.firstWarningDaysBefore} onChange={event => setSettings({ ...settings, firstWarningDaysBefore: Number(event.target.value) })} /></label>
            <label>Повтор після завершення, днів<input type="number" min="1" value={settings.repeatExpiredIntervalDays} onChange={event => setSettings({ ...settings, repeatExpiredIntervalDays: Number(event.target.value) })} /></label>
          </div>
          <button className="button button-dark button-wide" disabled={busy}>{busy ? 'Зберігаємо…' : 'Зберегти налаштування'}</button>
        </> : <div className="skeleton-block" />}
        <div className="settings-note"><span>i</span><p>Web Push надходить у підтримуваних браузерах після дозволу на сповіщення. Для локальної розробки відкривайте сайт на localhost або через HTTPS.</p></div>
        <button type="button" className="button button-quiet button-wide" disabled={busy} onClick={() => runAction('/api/notifications/test', () => 'Тестове сповіщення додано до історії.')}>Надіслати тестове сповіщення</button>
      </form>

      <section className="panel history-panel">
        <div className="panel-heading"><div><span className="eyebrow">Останні події</span><h2>Історія</h2></div><span className="count-badge">{history.filter(log => !log.isRead).length} нових</span></div>
        <div className="history-list">
          {history.map(log => <article className={`history-item ${log.isRead ? 'read' : ''}`} key={log.id}>
            <span className={`history-icon history-${log.type.toLowerCase()}`}>{log.type === 'Expired' ? '!' : log.type === 'Test' ? '✓' : '◷'}</span>
            <div className="history-copy"><div className="history-title"><strong>{log.title}</strong>{!log.isRead && <i className="unread-dot" />}</div><p>{log.message}</p><time>{new Date(log.createdAtUtc).toLocaleString('uk-UA', { dateStyle: 'medium', timeStyle: 'short' })}</time></div>
            {!log.isRead && <button className="mark-read" onClick={() => markRead(log.id)} title="Позначити прочитаним" aria-label="Позначити прочитаним">✓</button>}
          </article>)}
          {history.length === 0 && <div className="empty-state"><span className="empty-icon">◷</span><strong>Історія поки порожня</strong><small>Тут з’являться нагадування про ваші товари.</small></div>}
        </div>
      </section>
    </section>
  </div>
}
