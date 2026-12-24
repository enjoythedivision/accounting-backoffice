import { useState } from 'react'
import { messageFor } from '../utils/errors.js'

export default function LoginPage({ onLogin, sessionError }) {
  const [error, setError] = useState(null)
  const [submitting, setSubmitting] = useState(false)

  async function handleSubmit(event) {
    event.preventDefault()
    const form = new FormData(event.currentTarget)
    setError(null)
    setSubmitting(true)
    try {
      await onLogin(String(form.get('email')), String(form.get('password')))
    } catch (cause) {
      setError(messageFor(cause))
    } finally {
      setSubmitting(false)
    }
  }

  return (
    <main className="login-shell">
      <section className="login-card">
        <div className="brand-mark" aria-hidden="true">A</div>
        <p className="eyebrow">ACCOUNTING BACK OFFICE</p>
        <h1>Welcome back</h1>
        <p className="muted">Sign in with your employee account to continue.</p>
        {(error || sessionError) && <p className="message error" role="alert">{error || sessionError}</p>}
        <form className="stack" onSubmit={handleSubmit}>
          <label>
            Email
            <input name="email" type="email" autoComplete="username" required />
          </label>
          <label>
            Password
            <input name="password" type="password" autoComplete="current-password" required />
          </label>
          <button className="primary-button" type="submit" disabled={submitting}>
            {submitting ? 'Signing in…' : 'Sign in'}
          </button>
        </form>
      </section>
    </main>
  )
}
