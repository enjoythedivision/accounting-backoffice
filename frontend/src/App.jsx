import { useEffect, useState } from 'react'
import { getCsrfToken, getCurrentUser, login, logout } from './api.js'
import Header from './components/Header.jsx'
import ClientsPage from './pages/ClientsPage.jsx'
import LoginPage from './pages/LoginPage.jsx'
import { messageFor } from './utils/errors.js'
import './App.css'

export default function App() {
  const [user, setUser] = useState(null)
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(null)

  useEffect(() => {
    let active = true

    async function loadSession() {
      try {
        await getCsrfToken()
        const currentUser = await getCurrentUser()
        if (active) setUser(currentUser)
      } catch (cause) {
        if (active) setError(messageFor(cause))
      } finally {
        if (active) setLoading(false)
      }
    }

    void loadSession()
    return () => { active = false }
  }, [])

  async function handleLogin(email, password) {
    setError(null)
    await login(email, password)
    const currentUser = await getCurrentUser()
    if (!currentUser) throw new Error('Could not load your session. Please sign in again.')
    setUser(currentUser)
  }

  async function handleLogout() {
    setError(null)
    try {
      await logout()
      setUser(null)
    } catch (cause) {
      setError(messageFor(cause))
    }
  }

  if (loading) {
    return <main className="shell"><p className="muted">Loading your workspace…</p></main>
  }

  if (!user) {
    return <LoginPage onLogin={handleLogin} sessionError={error} />
  }

  return (
    <main className="shell">
      <Header email={user.email} onLogout={handleLogout} />
      {error && <p className="message error" role="alert">{error}</p>}
      <ClientsPage />
    </main>
  )
}
