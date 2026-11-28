import { useState, type FormEvent } from 'react'
import { ApiError } from '../api/client'
import { useAuth } from '../components/AuthProvider'

type AuthMode = 'login' | 'register'

export function AuthPage() {
  const { authenticate } = useAuth()
  const [mode, setMode] = useState<AuthMode>('login')
  const [displayName, setDisplayName] = useState('')
  const [email, setEmail] = useState('')
  const [password, setPassword] = useState('')
  const [confirmPassword, setConfirmPassword] = useState('')
  const [error, setError] = useState('')
  const [busy, setBusy] = useState(false)

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setError('')
    if (mode === 'register') {
      if (!displayName.trim()) return setError('Вкажіть ім’я або нікнейм.')
      if (password.length < 8) return setError('Пароль має містити щонайменше 8 символів.')
      if (password !== confirmPassword) return setError('Паролі не збігаються.')
    }

    setBusy(true)
    try {
      await authenticate(mode, { displayName, email: email.trim(), password, confirmPassword })
    } catch (caught) {
      setError(caught instanceof ApiError ? caught.message : 'Не вдалося виконати запит.')
    } finally {
      setBusy(false)
    }
  }

  return (
    <main className="auth-layout">
      <section className="auth-story">
        <a className="brand brand-light" href="#home" aria-label="ExpiraDa home">
          <span className="brand-mark">e</span><span>ExpiraDa</span>
        </a>
        <div className="story-copy">
          <span className="eyebrow eyebrow-light">Дбайте про те, що важливо</span>
          <h1>Менше прострочених.<br />Більше спокою.</h1>
          <p>Зберігайте товари в одному місці й вчасно помічайте терміни придатності.</p>
        </div>
        <div className="story-foot"><span className="story-orbit orbit-one" /><span className="story-orbit orbit-two" /><span className="story-orbit orbit-three" /><span className="orbit-core">✓</span></div>
        <span className="story-caption">Ваш порядок починається тут</span>
      </section>

      <section className="auth-panel">
        <div className="auth-card">
          <span className="eyebrow">Особистий простір</span>
          <h2>{mode === 'login' ? 'З поверненням' : 'Створіть акаунт'}</h2>
          <p className="muted">{mode === 'login' ? 'Увійдіть, щоб продовжити.' : 'Це займе лише хвилину.'}</p>

          <div className="auth-switch" role="tablist" aria-label="Режим автентифікації">
            <button className={mode === 'login' ? 'active' : ''} type="button" onClick={() => { setMode('login'); setError('') }}>Вхід</button>
            <button className={mode === 'register' ? 'active' : ''} type="button" onClick={() => { setMode('register'); setError('') }}>Реєстрація</button>
          </div>

          <form className="form-stack" onSubmit={submit}>
            {mode === 'register' && <label>Ім’я або нікнейм<input autoComplete="name" value={displayName} onChange={event => setDisplayName(event.target.value)} maxLength={100} required /></label>}
            <label>Email<input autoComplete="email" type="email" value={email} onChange={event => setEmail(event.target.value)} required /></label>
            <label>Пароль<input autoComplete={mode === 'login' ? 'current-password' : 'new-password'} type="password" value={password} onChange={event => setPassword(event.target.value)} minLength={mode === 'register' ? 8 : undefined} required /></label>
            {mode === 'register' && <label>Підтвердіть пароль<input autoComplete="new-password" type="password" value={confirmPassword} onChange={event => setConfirmPassword(event.target.value)} required /></label>}
            {error && <div className="alert alert-error" role="alert">{error}</div>}
            <button className="button button-primary button-wide" disabled={busy} type="submit">
              {busy ? 'Зачекайте…' : mode === 'login' ? 'Увійти' : 'Створити акаунт'}<span aria-hidden="true">→</span>
            </button>
          </form>
          <p className="auth-legal">Продовжуючи, ви погоджуєтесь відповідально використовувати сервіс.</p>
        </div>
      </section>
    </main>
  )
}
