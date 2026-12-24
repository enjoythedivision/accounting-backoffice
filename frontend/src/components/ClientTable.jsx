export default function ClientTable({ clients, onArchive }) {
  if (clients.length === 0) {
    return <p className="empty-state">No active clients yet. Add the first client above.</p>
  }

  return (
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
                <button className="text-button" type="button" onClick={() => void onArchive(client)}>
                  Archive
                </button>
              </td>
            </tr>
          ))}
        </tbody>
      </table>
    </div>
  )
}

function formatCurrency(amount) {
  return new Intl.NumberFormat(undefined, { style: 'currency', currency: 'EUR' }).format(amount)
}

