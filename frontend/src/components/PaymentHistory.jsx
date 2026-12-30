function historyDate(value) {
  const utc = /(?:Z|[+-]\d{2}:\d{2})$/.test(value) ? value : value + "Z";
  return new Date(utc).toLocaleString("el-GR", { timeZone: "Europe/Athens" });
}

export default function PaymentHistory({ history, error, busy, onClose, months }) {
  return (
    <section className="audit-history" aria-live="polite">
      <div className="audit-heading">
        <h2>Ιστορικό αλλαγών πληρωμής</h2>
        <button className="text" onClick={onClose}>Κλείσιμο</button>
      </div>
      {busy && <p>Φόρτωση ιστορικού…</p>}
      {error && <p role="alert">{error}</p>}
      {history && history.length === 0 && <p>Δεν υπάρχουν καταγεγραμμένες αλλαγές.</p>}
      {history && history.length > 0 && (
        <ul>
          {history.map((entry) => (
            <li key={entry.id}>
              <span>
                {months[entry.month - 1]} {entry.year}: {entry.previousPaidAt ? "Ακύρωση πληρωμής" : "Καταχώριση πληρωμής"} — {entry.amount} €
              </span>
              <span>{entry.actorEmail}</span>
              <time>{historyDate(entry.changedAtUtc)}</time>
            </li>
          ))}
        </ul>
      )}
    </section>
  );
}
