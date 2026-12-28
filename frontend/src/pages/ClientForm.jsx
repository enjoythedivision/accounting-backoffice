import { useState } from "react";
import { useNavigate, Link } from "react-router-dom";
import { createClient, updateClient } from "../api";

export default function ClientForm({ client, onSaved, onCancel }) {
  const navigate = useNavigate();
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");

  async function handleSubmit(e) {
    e.preventDefault();
    const form = new FormData(e.currentTarget);
    const data = {
      fullName: form.get("fullName").trim(),
      phone: form.get("phone").trim() || null,
      email: form.get("email").trim() || null,
      monthlyFee: Number(form.get("monthlyFee"))
    };
    if (!data.fullName) return setError("Συμπλήρωσε το όνομα του πελάτη.");
    setBusy(true);
    setError("");
    try {
      if (client) {
        await updateClient(client.id, data);
        onSaved({ ...client, ...data });
      } else {
        const created = await createClient(data);
        navigate("/clients/" + created.id, { replace: true });
      }
    } catch (err) {
      setError(err.message);
      setBusy(false);
    }
  }

  return <section className="editor">
    <h1>{client ? "Επεξεργασία πελάτη" : "Νέος πελάτης"}</h1>
    <form onSubmit={handleSubmit}>
      <label>Ονοματεπώνυμο ή επωνυμία<input name="fullName" defaultValue={client?.fullName} required /></label>
      <label>Τηλέφωνο <small>(προαιρετικό)</small><input type="tel" name="phone" defaultValue={client?.phone || ""} /></label>
      <label>Email <small>(προαιρετικό)</small><input type="email" name="email" defaultValue={client?.email || ""} /></label>
      <label>Μηνιαία χρέωση (€)
        <input type="number" name="monthlyFee" min="1" max="999" step="1" inputMode="numeric" defaultValue={client?.monthlyFee} required />
        <small>{client ? "Οι ήδη καταχωρισμένες χρεώσεις παραμένουν ίδιες." : "Ακέραιο ποσό από 1 έως 999 €."}</small>
      </label>
      {error && <p role="alert">{error}</p>}
      <div className="actions">
        <button disabled={busy}>{busy ? "Αποθήκευση…" : "Αποθήκευση"}</button>
        {client ? <button type="button" className="text" disabled={busy} onClick={onCancel}>Ακύρωση</button> : <Link to="/">Ακύρωση</Link>}
      </div>
    </form>
  </section>;
}
