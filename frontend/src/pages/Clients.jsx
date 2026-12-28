import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { getClients } from "../api";

function normalize(text) {
  return (text || "")
    .toLowerCase()
    .normalize("NFD")
    .replace(/\p{M}/gu, "")
    .replaceAll("ς", "σ")
    .replace(/\s/g, "");
}

export default function Clients({ archived = false }) {
  const [clients, setClients] = useState(null);
  const [error, setError] = useState("");
  const [search, setSearch] = useState("");

  useEffect(() => {
    async function loadClients() {
      try {
        const data = await getClients(!archived);
        data.sort((a, b) => a.fullName.localeCompare(b.fullName, "el"));
        setClients(data);
      } catch (err) {
        setError(err.message);
      }
    }

    loadClients();
  }, [archived]);

  const query = normalize(search);

  function matchesSearch(value) {
    return normalize(value).includes(query);
  }

  const results = clients?.filter((client) =>
    [client.fullName, client.phone, client.email].some(matchesSearch),
  );

  function emptyMessage() {
    if (search) return "Δεν βρέθηκε πελάτης με αυτά τα στοιχεία.";
    if (archived) return "Δεν υπάρχουν αρχειοθετημένοι πελάτες.";
    return "Δεν υπάρχουν ακόμη πελάτες. Επίλεξε «Νέος πελάτης» για την πρώτη καταχώριση.";
  }

  return (
    <>
      <div className="heading">
        <h1>{archived ? "Αρχείο πελατών" : "Πελάτες"}</h1>
        {!archived && (
          <Link className="button" to="/clients/new">
            + Νέος πελάτης
          </Link>
        )}
      </div>
      <section className="clients">
        <div className="search">
          <input
            type="search"
            aria-label="Αναζήτηση πελάτη"
            placeholder="Όνομα, τηλέφωνο ή email"
            value={search}
            onChange={(e) => setSearch(e.target.value)}
          />
          {clients && (
            <span aria-live="polite">
              {search ? results.length + " από " : ""}
              {clients.length} {clients.length === 1 ? "πελάτης" : "πελάτες"}
            </span>
          )}
        </div>
        {error && <p role="alert">{error}</p>}
        {!clients && !error && <p>Φόρτωση πελατών…</p>}
        {results?.length === 0 && <p className="empty">{emptyMessage()}</p>}
        {results?.length > 0 && (
          <div className="directory">
            <div className="columns">
              <span>Ονοματεπώνυμο / Επωνυμία</span>
              <span>Τηλέφωνο</span>
              <span>Email</span>
              <span>Μηνιαία χρέωση</span>
            </div>
            {results.map((client) => (
              <Link key={client.id} className="columns" to={"/clients/" + client.id}>
                <strong>{client.fullName}</strong>
                <span>{client.phone || "—"}</span>
                <span>{client.email || "—"}</span>
                <strong>{client.monthlyFee} €</strong>
              </Link>
            ))}
          </div>
        )}
      </section>
    </>
  );
}
