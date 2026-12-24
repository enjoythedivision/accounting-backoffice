import { useEffect, useState } from 'react'
import { archiveClient, createClient, getClients } from '../api.js'
import ClientForm from '../components/ClientForm.jsx'
import ClientTable from '../components/ClientTable.jsx'
import { messageFor } from '../utils/errors.js'

export default function ClientsPage() {
  const [clients, setClients] = useState([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState(null)

  useEffect(() => {
    let active = true

    async function loadClients() {
      try {
        const result = await getClients()
        if (active) setClients(result)
      } catch (cause) {
        if (active) setError(messageFor(cause))
      } finally {
        if (active) setLoading(false)
      }
    }

    void loadClients()
    return () => { active = false }
  }, [])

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

  if (loading) {
    return <section className="content"><p className="muted">Loading clients…</p></section>
  }

  return (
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
        <ClientTable clients={clients} onArchive={handleArchiveClient} />
      </section>
    </section>
  )
}
