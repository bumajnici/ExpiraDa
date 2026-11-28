import { useCallback, useEffect, useState, type FormEvent } from 'react'
import { ApiError, apiRequest } from '../api/client'
import type { NotificationLog, NotificationSettings } from '../types/api'

export function NotificationsPage() {
  const [settings, setSettings] = useState<NotificationSettings | null>(null)
  const [history, setHistory] = useState<NotificationLog[]>([])
  const [message, setMessage] = useState('')
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)

  const loadHistory = useCallback(async () => setHistory(await apiRequest<NotificationLog[]>('/api/notifications/history?take=30')), [])

  useEffect(() => {
    Promise.all([
      apiRequest<NotificationSettings>('/api/notifications/settings'),
      apiRequest<NotificationLog[]>('/api/notifications/history?take=30'),
    ]).then(([nextSettings, nextHistory]) => { setSettings(nextSettings); setHistory(nextHistory) })
      .catch(caught => setError(caught instanceof ApiError ? caught.message : 'Не вдалося завантажити сповіщення.'))
  }, [])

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
    } catch (caught) { setError(caught instanceof ApiError ? caught.message : 'Не вдалося зберегти налаштування.') }
    finally { setBusy(false) }
  }

  async function runAction(path: string, success: (result: unknown) => string) {
    setBusy(true); setError(''); setMessage('')
    try {
      const result = await apiRequest<unknown>(path, { method: 'POST' })
      setMessage(success(result))
      await loadHistory()
    } catch (caught) { setError(caught instanceof ApiError ? caught.message : 'Не вдалося виконати дію.') }
    finally { setBusy(false) }
  }

  async function markRead(id: string) {
    try {
      await apiRequest<void>(`/api/notifications/${id}/read`, { method: 'POST' })
      setHistory(current => current.map(log => log.id === id ? { ...log, isRead: true } : log))
    } catch (caught) { setError(caught instanceof ApiError ? caught.message : 'Не вдалося оновити сповіщення.') }
  }

  return <div className="page-grid">
    <section className="page-heading"><div><span className="eyebrow">Завжди вчасно</span><h1>Сповіщення</h1><p className="muted">Оберіть канали й налаштуйте нагадування про терміни.</p></div><button className="button button-primary" disabled={busy} onClick={() => runAction('/api/notifications/check-now', result => `Перевірку завершено. Створено сповіщень: ${result}.`)}>Перевірити зараз<span>↻</span></button></section>
    {error && <div className="alert alert-error" role="alert">{error}</div>}{message && <div className="alert alert-success" role="status">{message}</div>}
    <section className="notifications-layout">
      <form className="panel settings-panel" onSubmit={saveSettings}>
        <div className="panel-heading"><div><span className="eyebrow">Ваші уподобання</span><h2>Канали та правила</h2></div><span className="settings-icon">⌁</span></div>
        {settings ? <>
          <label className="toggle-row"><span className="toggle-copy"><strong>Web Push</strong><small>Сповіщення у браузері</small></span><input type="checkbox" checked={settings.webPushEnabled} onChange={event => setSettings({ ...settings, webPushEnabled: event.target.checked })} /></label>
          <label className="toggle-row"><span className="toggle-copy"><strong>Email</strong><small>Надсилання на вашу пошту</small></span><input type="checkbox" checked={settings.emailEnabled} onChange={event => setSettings({ ...settings, emailEnabled: event.target.checked })} /></label>
          <div className="settings-divider" />
          <div className="form-grid settings-numbers">
            <label>Перше попередження, днів<input type="number" min="1" value={settings.firstWarningDaysBefore} onChange={event => setSettings({ ...settings, firstWarningDaysBefore: Number(event.target.value) })} /></label>
            <label>Повтор після завершення, днів<input type="number" min="1" value={settings.repeatExpiredIntervalDays} onChange={event => setSettings({ ...settings, repeatExpiredIntervalDays: Number(event.target.value) })} /></label>
          </div>
          <button className="button button-dark button-wide" disabled={busy}>{busy ? 'Зберігаємо…' : 'Зберегти налаштування'}</button>
        </> : <div className="skeleton-block" />}
        <div className="settings-note"><span>i</span><p>У режимі розробки доставка каналами імітується. Запис з’явиться в історії сповіщень.</p></div>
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
