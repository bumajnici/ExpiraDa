import { useEffect, useState, type FormEvent } from 'react'
import { apiRequest, getUserErrorMessage } from '../api/client'
import { useAuth } from '../components/AuthProvider'

export function ProfilePage() {
  const { profile, updateProfile, logout } = useAuth()
  const [displayName, setDisplayName] = useState(profile?.displayName ?? '')
  const [email, setEmail] = useState(profile?.email ?? '')
  const [currentPassword, setCurrentPassword] = useState('')
  const [newPassword, setNewPassword] = useState('')
  const [confirmNewPassword, setConfirmNewPassword] = useState('')
  const [message, setMessage] = useState('')
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)

  useEffect(() => { setDisplayName(profile?.displayName ?? ''); setEmail(profile?.email ?? '') }, [profile])

  async function saveProfile(event: FormEvent<HTMLFormElement>) {
    event.preventDefault(); setBusy(true); setError(''); setMessage('')
    try { await updateProfile(displayName.trim(), email.trim()); setMessage('Профіль оновлено.') }
    catch (caught) { setError(getUserErrorMessage(caught, 'Не вдалося зберегти зміни профілю. Перевірте дані та спробуйте ще раз.')) }
    finally { setBusy(false) }
  }

  async function changePassword(event: FormEvent<HTMLFormElement>) {
    event.preventDefault(); setError(''); setMessage('')
    if (newPassword.length < 8) return setError('Новий пароль має містити щонайменше 8 символів.')
    if (newPassword !== confirmNewPassword) return setError('Нові паролі не збігаються.')
    setBusy(true)
    try {
      await apiRequest<void>('/api/users/me/password', { method: 'PUT', body: JSON.stringify({ currentPassword, newPassword, confirmNewPassword }) })
      setCurrentPassword(''); setNewPassword(''); setConfirmNewPassword(''); setMessage('Пароль змінено.')
    } catch (caught) { setError(getUserErrorMessage(caught, 'Не вдалося змінити пароль. Перевірте поточний пароль і спробуйте ще раз.')) }
    finally { setBusy(false) }
  }

  return <div className="page-grid profile-page">
    <section className="page-heading"><div><span className="eyebrow">Ваш акаунт</span><h1>Профіль</h1><p className="muted">Керуйте особистими даними та доступом.</p></div><button className="button button-quiet" onClick={logout}>Вийти з акаунта<span>↗</span></button></section>
    {error && <div className="alert alert-error" role="alert">{error}</div>}{message && <div className="alert alert-success" role="status">{message}</div>}
    <div className="profile-layout">
      <section className="panel profile-card"><div className="profile-avatar">{(profile?.displayName || profile?.email || 'E').charAt(0).toUpperCase()}</div><span className="eyebrow">Обліковий запис</span><h2>{profile?.displayName}</h2><p className="muted">{profile?.email}</p><div className="profile-meta"><span>Дата реєстрації</span><strong>{profile ? new Date(profile.createdAtUtc).toLocaleDateString('uk-UA') : '—'}</strong></div></section>
      <div className="profile-forms">
        <form className="panel profile-form" onSubmit={saveProfile}><div className="panel-heading"><div><span className="eyebrow">Особисті дані</span><h2>Профіль</h2></div></div><div className="form-stack"><label>Ім’я або нікнейм<input value={displayName} onChange={event => setDisplayName(event.target.value)} maxLength={100} required /></label><label>Email<input type="email" value={email} onChange={event => setEmail(event.target.value)} required /></label><button className="button button-primary" disabled={busy}>Зберегти зміни<span>→</span></button></div></form>
        <form className="panel profile-form" onSubmit={changePassword}><div className="panel-heading"><div><span className="eyebrow">Безпека</span><h2>Змінити пароль</h2></div></div><div className="form-stack"><label>Поточний пароль<input type="password" autoComplete="current-password" value={currentPassword} onChange={event => setCurrentPassword(event.target.value)} required /></label><label>Новий пароль<input type="password" autoComplete="new-password" minLength={8} value={newPassword} onChange={event => setNewPassword(event.target.value)} required /></label><label>Підтвердіть новий пароль<input type="password" autoComplete="new-password" value={confirmNewPassword} onChange={event => setConfirmNewPassword(event.target.value)} required /></label><button className="button button-dark" disabled={busy}>Оновити пароль<span>→</span></button></div></form>
      </div>
    </div>
  </div>
}
