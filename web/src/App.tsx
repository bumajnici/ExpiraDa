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
  const [accountMenuOpen, setAccountMenuOpen] = useState(false)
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

  if (loading) return <div className="loading-screen"><span className="brand-mark">e</span><span>Завантажуємо ваш простір…</span></div>
  if (!profile) return <AuthPage />

  return <div className="app-shell">
    <header className="topbar">
      <a className="brand" href="#home" onClick={event => { event.preventDefault(); setSection('inventory') }}><span className="brand-mark">e</span><span>ExpiraDa</span></a>
      <div className="header-caption">Ваші запаси — під контролем</div>
      <div className="account-nav" ref={accountMenuRef}>
        <button className={`account-button ${accountMenuOpen ? 'active' : ''}`} onClick={() => setAccountMenuOpen(open => !open)} aria-expanded={accountMenuOpen} aria-haspopup="menu">
          <span className="account-avatar">{profile.displayName.charAt(0).toUpperCase()}</span><span className="account-name">{profile.displayName}</span><span className="account-caret">⌄</span>
        </button>
        {accountMenuOpen && <div className="account-menu" role="menu">
          <div className="account-menu-identity"><span className="account-avatar account-avatar-large">{profile.displayName.charAt(0).toUpperCase()}</span><strong>{profile.displayName}</strong><span>{profile.email}</span></div>
          <button role="menuitem" onClick={() => { setSection('profile'); setAccountMenuOpen(false) }}>Мій профіль</button>
          <button role="menuitem" onClick={() => { setSection('notifications'); setAccountMenuOpen(false) }}>Налаштування сповіщень</button>
          <button className="account-menu-logout" role="menuitem" onClick={logout}>Вийти з акаунта</button>
        </div>}
      </div>
    </header>
    <main className="main-content">
      {section === 'inventory' && <InventoryPage />}
      {section === 'notifications' && <NotificationsPage />}
      {section === 'profile' && <ProfilePage />}
    </main>
    <footer className="app-footer"><span>ExpiraDa</span><span>Дбайливо стежимо за важливим</span></footer>
  </div>
}
