import { useState } from 'react'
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

  if (loading) return <div className="loading-screen"><span className="brand-mark">e</span><span>Завантажуємо ваш простір…</span></div>
  if (!profile) return <AuthPage />

  return <div className="app-shell">
    <header className="topbar">
      <a className="brand" href="#home" onClick={event => { event.preventDefault(); setSection('inventory') }}><span className="brand-mark">e</span><span>ExpiraDa</span></a>
      <nav className="main-nav" aria-label="Основна навігація">
        <button className={section === 'inventory' ? 'active' : ''} onClick={() => setSection('inventory')}><span className="nav-icon">▤</span>Мої списки</button>
        <button className={section === 'notifications' ? 'active' : ''} onClick={() => setSection('notifications')}><span className="nav-icon">◷</span>Сповіщення</button>
      </nav>
      <div className="account-nav">
        <button className={`account-button ${section === 'profile' ? 'active' : ''}`} onClick={() => setSection('profile')}>
          <span className="account-avatar">{profile.displayName.charAt(0).toUpperCase()}</span><span className="account-name">{profile.displayName}</span><span className="account-caret">⌄</span>
        </button>
        <button className="logout-button" onClick={logout} title="Вийти" aria-label="Вийти з акаунта">↗</button>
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
