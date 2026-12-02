import { useEffect, useRef, useState } from 'react'
import { AuthProvider, useAuth } from './components/AuthProvider'
import { AuthPage } from './pages/AuthPage'
import { InventoryPage } from './pages/InventoryPage'
import { NotificationsPage } from './pages/NotificationsPage'
import { ProfilePage } from './pages/ProfilePage'

type Section = 'inventory' | 'notifications' | 'profile'

export default function App() {
  return <AuthProvider><Application /></AuthProvider>
}

function Application() {
  const { profile, loading, logout } = useAuth()
  const [section, setSection] = useState<Section>('inventory')
  const [pathname, setPathname] = useState(window.location.pathname)
  const [accountMenuOpen, setAccountMenuOpen] = useState(false)
  const [verificationMode, setVerificationMode] = useState(false)
  const accountMenuRef = useRef<HTMLDivElement>(null)

  useEffect(() => {
    function closeOnOutsideClick(event: MouseEvent) {
      if (!accountMenuRef.current?.contains(event.target as Node)) setAccountMenuOpen(false)
    }
    function closeOnEscape(event: KeyboardEvent) {
      if (event.key === 'Escape') setAccountMenuOpen(false)
    }
    document.addEventListener('mousedown', closeOnOutsideClick)
    document.addEventListener('keydown', closeOnEscape)
    return () => {
      document.removeEventListener('mousedown', closeOnOutsideClick)
      document.removeEventListener('keydown', closeOnEscape)
    }
  }, [])

  useEffect(() => {
    const syncPath = () => setPathname(window.location.pathname)
    window.addEventListener('popstate', syncPath)
    return () => window.removeEventListener('popstate', syncPath)
  }, [])

  function navigate(path: string) {
    if (window.location.pathname !== path) window.history.pushState({}, '', path)
    setPathname(path)
  }

  const listId = pathname.match(/^\/lists\/([^/]+)\/?$/)?.[1] ?? null

  if (loading) return <div className="loading-screen"><span className="brand-mark">e</span><span>Завантажуємо ваш простір…</span></div>
  if (!profile) return <AuthPage />
  if (verificationMode) return <AuthPage initialMode="verify" initialEmail={profile.email} onVerified={() => setVerificationMode(false)} />

  return <div className="app-shell">
    <header className="topbar">
      <a className="brand" href="/" onClick={event => { event.preventDefault(); setSection('inventory'); navigate('/') }}><span className="brand-mark">e</span><span>ExpiraDa</span></a>
      <div className="account-nav" ref={accountMenuRef}>
        <button className={`account-button ${accountMenuOpen ? 'active' : ''}`} onClick={() => setAccountMenuOpen(open => !open)} aria-expanded={accountMenuOpen} aria-haspopup="menu">
          <span className="account-avatar">{profile.displayName.charAt(0).toUpperCase()}</span><span className="account-name">{profile.displayName}</span><span className="account-caret">⌄</span>
        </button>
        {accountMenuOpen && <div className="account-menu" role="menu">
          <div className="account-menu-identity"><span className="account-avatar account-avatar-large">{profile.displayName.charAt(0).toUpperCase()}</span><strong>{profile.displayName}</strong><span>{profile.email}</span></div>
          <button role="menuitem" onClick={() => { setSection('profile'); navigate('/'); setAccountMenuOpen(false) }}>Мій профіль</button>
          <button role="menuitem" onClick={() => { setSection('notifications'); navigate('/'); setAccountMenuOpen(false) }}>Налаштування сповіщень</button>
          <button className="account-menu-logout" role="menuitem" onClick={logout}>Вийти з акаунта</button>
        </div>}
      </div>
    </header>
    <main className="main-content">
      {section === 'inventory' && <InventoryPage listId={listId} onNavigateToList={id => navigate(id ? `/lists/${encodeURIComponent(id)}` : '/')} onEmailVerificationRequired={() => setVerificationMode(true)} />}
      {section === 'notifications' && <NotificationsPage />}
      {section === 'profile' && <ProfilePage />}
    </main>
    <footer className="app-footer"><span>ExpiraDa</span><span>Дбайливо стежимо за важливим</span></footer>
  </div>
}
