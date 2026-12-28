import { useState } from "react";
import { useNavigate, Link } from "react-router-dom";
import { createClient, updateClient } from "../api";

export default function ClientForm({ client, onSaved, onCancel }) {
  const [fullName, setFullName] = useState(client?.fullName ?? "");
  const [phone, setPhone] = useState(client?.phone ?? "");
  const [email, setEmail] = useState(client?.email ?? "");
  const [monthlyFee, setMonthlyFee] = useState(client?.monthlyFee ?? "");
  const navigate = useNavigate();
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");

  async function handleSubmit(e) {
    e.preventDefault();
    const data = {
      fullName: fullName.trim(),
      phone: phone.trim() || null,
      email: email.trim() || null,
      monthlyFee: Number(monthlyFee),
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

  return (
    <section className="editor">
      <h1>{client ? "Επεξεργασία πελάτη" : "Νέος πελάτης"}</h1>
      <form onSubmit={handleSubmit}>
        <label>
          Ονοματεπώνυμο ή επωνυμία
          <input
            name="fullName"
            value={fullName}
            onChange={(e) => setFullName(e.target.value)}
            required
          />
        </label>
        <label>
          Τηλέφωνο <small>(προαιρετικό)</small>
          <input type="tel" name="phone" value={phone} onChange={(e) => setPhone(e.target.value)} />
        </label>
        <label>
          Email <small>(προαιρετικό)</small>
          <input
            type="email"
            name="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
          />
        </label>
        <label>
          Μηνιαία χρέωση (€)
          <input
            type="number"
            name="monthlyFee"
            min="1"
            max="999"
            step="1"
            inputMode="numeric"
            value={monthlyFee}
            onChange={(e) => setMonthlyFee(e.target.value)}
            required
          />
          <small>
            {client
              ? "Οι ήδη καταχωρισμένες χρεώσεις παραμένουν ίδιες."
              : "Ακέραιο ποσό από 1 έως 999 €."}
          </small>
        </label>
        {error && <p role="alert">{error}</p>}
        <div className="actions">
          <button disabled={busy}>{busy ? "Αποθήκευση…" : "Αποθήκευση"}</button>
          {client ? (
            <button type="button" className="text" disabled={busy} onClick={onCancel}>
              Ακύρωση
            </button>
          ) : (
            <Link to="/">Ακύρωση</Link>
          )}
        </div>
      </form>
    </section>
  );
}
