import { useEffect, useState } from 'react'
import {
  archiveClient,
  createClient,
  getClients,
  getCsrfToken,
  getCurrentUser,
  login,
  logout,
} from './api.js'
import './App.css'

function App() {
  const [email, setEmail] = useState(null)
  const [clients, setClients] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(null)

  useEffect(() => {
    let active = true

    async function load() {
      try {
        await getCsrfToken()
        const user = await getCurrentUser()
        if (!active) return
        setEmail(user?.email ?? null)
        if (user) setClients(await getClients())
      } catch (cause) {
        if (active) setError(messageFor(cause))
      } finally {
        if (active) setLoading(false)
      }
    }

    void load()
    return () => {
      active = false
    }
  }, [])

  async function handleLogin(event) {
    event.preventDefault()
    setError(null)
    const form = new FormData(event.currentTarget)
    try {
      await login(String(form.get('email')), String(form.get('password')))
      const user = await getCurrentUser()
      setEmail(user?.email ?? null)
      if (user) setClients(await getClients())
    } catch (cause) {
      setError(messageFor(cause))
    }
  }

  async function handleCreateClient(request) {
    setError(null)
    try {
      const client = await createClient(request)
      setClients((current) => [...current, client].sort((a, b) => a.fullName.localeCompare(b.fullName)))
      return true
    } catch (cause) {
      setError(messageFor(cause))
      return false
    }
  }

  async function handleArchiveClient(client) {
    if (!window.confirm(`Archive ${client.fullName}?`)) return
    setError(null)
    try {
      await archiveClient(client.id)
      setClients((current) => current.filter((item) => item.id !== client.id))
    } catch (cause) {
      setError(messageFor(cause))
    }
  }

  async function handleLogout() {
    setError(null)
    try {
      await logout()
      setEmail(null)
      setClients([])
    } catch (cause) {
      setError(messageFor(cause))
    }
  }

  if (loading) {
    return <main className="shell"><p className="muted">Loading your workspace…</p></main>
  }

  if (!email) {
    return (
      <main className="login-shell">
        <section className="login-card">
          <div className="brand-mark" aria-hidden="true">A</div>
          <p className="eyebrow">ACCOUNTING BACK OFFICE</p>
          <h1>Welcome back</h1>
          <p className="muted">Sign in with your employee account to continue.</p>
          {error && <p className="message error" role="alert">{error}</p>}
          <form className="stack" onSubmit={handleLogin}>
            <label>
              Email
              <input name="email" type="email" autoComplete="username" required />
            </label>
            <label>
              Password
              <input name="password" type="password" autoComplete="current-password" required />
            </label>
            <button className="primary-button" type="submit">Sign in</button>
          </form>
        </section>
      </main>
    )
  }

  return (
    <main className="shell">
      <header className="topbar">
        <a className="brand" href="/" aria-label="Accounting Back Office home">
          <span className="brand-mark small" aria-hidden="true">A</span>
          <span>Accounting <strong>Back Office</strong></span>
        </a>
        <div className="user-menu">
          <span className="user-email">{email}</span>
          <button className="quiet-button" type="button" onClick={() => void handleLogout()}>Sign out</button>
        </div>
      </header>

      <section className="content">
        <div className="page-heading">
          <div>
            <p className="eyebrow">WORKSPACE</p>
            <h1>Clients</h1>
            <p className="muted">Manage client records and their monthly fees.</p>
          </div>
          <span className="count-badge">{clients.length} active</span>
        </div>

        {error && <p className="message error" role="alert">{error}</p>}

        <section className="panel">
          <h2>Add a client</h2>
          <ClientForm onSubmit={handleCreateClient} />
        </section>

        <section className="panel">
          <div className="panel-heading">
            <h2>Active clients</h2>
            <span className="muted">{clients.length} total</span>
          </div>
          {clients.length === 0 ? (
            <p className="empty-state">No active clients yet. Add the first client above.</p>
          ) : (
            <div className="table-wrap">
              <table>
                <thead>
                  <tr><th>Name</th><th>Email</th><th>Phone</th><th className="amount">Monthly fee</th><th /></tr>
                </thead>
                <tbody>
                  {clients.map((client) => (
                    <tr key={client.id}>
                      <td className="client-name">{client.fullName}</td>
                      <td>{client.email || '—'}</td>
                      <td>{client.phone || '—'}</td>
                      <td className="amount">{formatCurrency(client.monthlyFee)}</td>
                      <td className="actions">
                        <button className="text-button" type="button" onClick={() => void handleArchiveClient(client)}>
                          Archive
                        </button>
                      </td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          )}
        </section>
      </section>
    </main>
  )
}

function ClientForm({ onSubmit }) {
  const [submitting, setSubmitting] = useState(false)

  async function submit(event) {
    event.preventDefault()
    const formElement = event.currentTarget
    const form = new FormData(formElement)
    setSubmitting(true)
    try {
      const succeeded = await onSubmit({
        fullName: String(form.get('fullName')),
        email: String(form.get('email')) || null,
        phone: String(form.get('phone')) || null,
        monthlyFee: Number(form.get('monthlyFee')),
      })
      if (succeeded) formElement.reset()
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <form className="client-form" onSubmit={(event) => void submit(event)}>
      <label>
        Full name
        <input name="fullName" maxLength={200} required />
      </label>
      <label>
        Email <span className="optional">optional</span>
        <input name="email" type="email" maxLength={254} />
      </label>
      <label>
        Phone <span className="optional">optional</span>
        <input name="phone" type="tel" maxLength={30} />
      </label>
      <label>
        Monthly fee
        <span className="currency-input">
          <span>€</span>
          <input name="monthlyFee" type="number" min="0.01" max="9999" step="0.01" required />
        </span>
      </label>
      <button className="primary-button add-button" type="submit" disabled={submitting}>
        {submitting ? 'Adding…' : 'Add client'}
      </button>
    </form>
  )
}

function formatCurrency(amount) {
  return new Intl.NumberFormat(undefined, { style: 'currency', currency: 'EUR' }).format(amount)
}

function messageFor(cause) {
  return cause instanceof Error ? cause.message : 'Something went wrong. Please try again.'
}

export default App
