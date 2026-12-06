import { useState, type FormEvent } from 'react'
import { getUserErrorMessage } from '../api/client'
import { resendVerificationEmail, verifyEmail } from '../api/auth'
import { useAuth } from '../components/AuthProvider'

type AuthMode = 'login' | 'register' | 'verify'

export function AuthPage({ initialMode = 'login', initialEmail = '', onVerified }: { initialMode?: AuthMode; initialEmail?: string; onVerified?: () => void }) {
  const { authenticate } = useAuth()
  const [mode, setMode] = useState<AuthMode>(initialMode)
  const [displayName, setDisplayName] = useState('')
  const [email, setEmail] = useState(initialEmail)
  const [password, setPassword] = useState('')
  const [confirmPassword, setConfirmPassword] = useState('')
  const [verificationCode, setVerificationCode] = useState('')
  const [error, setError] = useState('')
  const [success, setSuccess] = useState('')
  const [busy, setBusy] = useState(false)

  async function submit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()
    setError('')
    setSuccess('')
    if (mode === 'verify') {
      setBusy(true)
      try {
        await verifyEmail(email.trim(), verificationCode.trim())
        if (onVerified) {
          onVerified()
          return
        }
        setSuccess('Email підтверджено. Виконуємо вхід…')
        if (password) {
          await authenticate('login', { displayName, email: email.trim(), password, confirmPassword })
        } else {
          setMode('login')
          setPassword('')
        }
      } catch (caught) {
        setError(getUserErrorMessage(caught, 'Не вдалося підтвердити адресу електронної пошти. Спробуйте ще раз.'))
      } finally {
        setBusy(false)
      }
      return
    }
    if (mode === 'register') {
      if (!displayName.trim()) return setError('Вкажіть ім’я або нікнейм.')
      if (password.length < 8) return setError('Пароль має містити щонайменше 8 символів.')
      if (password !== confirmPassword) return setError('Паролі не збігаються.')
    }

    setBusy(true)
    try {
      const verificationRequired = await authenticate(mode, { displayName, email: email.trim(), password, confirmPassword })
      if (mode === 'register' && verificationRequired) {
        setMode('verify')
        setSuccess('Ми надіслали лист із токеном підтвердження. Перевірте пошту та введіть токен нижче.')
        setVerificationCode('')
      }
    } catch (caught) {
      setError(getUserErrorMessage(caught, 'Не вдалося виконати запит. Перевірте введені дані та спробуйте ще раз.'))
    } finally {
      setBusy(false)
    }
  }

  async function resendEmail() {
    setError('')
    setSuccess('')
    if (!email.trim()) return setError('Спочатку введіть email.')
    setBusy(true)
    try {
      await resendVerificationEmail(email.trim())
      setSuccess('Якщо для цієї адреси є непідтверджений акаунт, лист надіслано. Перевірте також папку «Спам».')
    } catch (caught) {
      setError(getUserErrorMessage(caught, 'Не вдалося надіслати лист. Спробуйте ще раз трохи пізніше.'))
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
          <h1>Менше прострочених.<br />Більше спокою.</h1>
          <p>Зберігайте товари в одному місці й вчасно помічайте терміни придатності.</p>
        </div>
        <div className="story-foot"><span className="story-orbit orbit-one" /><span className="story-orbit orbit-two" /><span className="story-orbit orbit-three" /><span className="orbit-core">✓</span></div>
        <span className="story-caption">Ваш порядок починається тут</span>
      </section>

      <section className="auth-panel">
        <div className="auth-card">
          <span className="eyebrow">Особистий простір</span>
          <h2>{mode === 'login' ? 'З поверненням' : mode === 'register' ? 'Створіть акаунт' : 'Підтвердіть email'}</h2>
          <p className="muted">{mode === 'login' ? 'Увійдіть, щоб продовжити.' : mode === 'register' ? 'Це займе лише хвилину.' : `Введіть токен із листа для ${email}.`}</p>

          {mode !== 'verify' && <div className="auth-switch" role="tablist" aria-label="Режим автентифікації">
            <button className={mode === 'login' ? 'active' : ''} type="button" onClick={() => { setMode('login'); setError(''); setSuccess('') }}>Вхід</button>
            <button className={mode === 'register' ? 'active' : ''} type="button" onClick={() => { setMode('register'); setError(''); setSuccess('') }}>Реєстрація</button>
          </div>}

          <form className="form-stack" onSubmit={submit}>
            {mode === 'register' && <label>Ім’я або нікнейм<input autoComplete="name" value={displayName} onChange={event => setDisplayName(event.target.value)} maxLength={100} required /></label>}
            <label>Email<input autoComplete="email" type="email" value={email} onChange={event => setEmail(event.target.value)} required /></label>
            {mode === 'verify' && <label>Токен із листа<input autoComplete="one-time-code" spellCheck={false} value={verificationCode} onChange={event => setVerificationCode(event.target.value)} required /></label>}
            {mode !== 'verify' && <label>Пароль<input autoComplete={mode === 'login' ? 'current-password' : 'new-password'} type="password" value={password} onChange={event => setPassword(event.target.value)} minLength={mode === 'register' ? 8 : undefined} required /></label>}
            {mode === 'register' && <label>Підтвердіть пароль<input autoComplete="new-password" type="password" value={confirmPassword} onChange={event => setConfirmPassword(event.target.value)} required /></label>}
            {error && <div className="alert alert-error" role="alert">{error}</div>}
            {success && <div className="alert alert-success" role="status">{success}</div>}
            <button className="button button-primary button-wide" disabled={busy} type="submit">
              {busy ? 'Зачекайте…' : mode === 'login' ? 'Увійти' : mode === 'register' ? 'Створити акаунт' : 'Підтвердити email'}<span aria-hidden="true">→</span>
            </button>
          </form>
          {mode === 'verify' && <div className="verification-actions">
            <button type="button" disabled={busy} onClick={resendEmail}>Надіслати лист повторно</button>
            <button type="button" disabled={busy} onClick={() => { setMode('login'); setError(''); setSuccess('') }}>Повернутися до входу</button>
          </div>}
          {mode === 'login' && <button className="verification-link" type="button" onClick={() => { setMode('verify'); setError(''); setSuccess('') }}>Підтвердити email або надіслати лист повторно</button>}
          <p className="auth-legal">Продовжуючи, ви погоджуєтесь відповідально використовувати сервіс.</p>
        </div>
      </section>
    </main>
  )
}
