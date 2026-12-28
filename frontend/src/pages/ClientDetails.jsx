import { useState, useEffect } from "react";
import { useParams, Link, useLocation, useNavigate } from "react-router-dom";
import { getClient, toggleClient } from "../api";
import Payments from "../components/Payments";
import Notes from "../components/Notes";
import ClientForm from "./ClientForm";

export default function ClientDetails() {
  const { id } = useParams();
  const { state } = useLocation();
  const navigate = useNavigate();
  const [client, setClient] = useState(null);
  const [editing, setEditing] = useState(false);
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    async function loadClient() {
      try {
        const data = await getClient(id);
        setClient(data);
      } catch (err) {
        setError(err.message);
      }
    }

    loadClient();
  }, [id]);

  async function changeStatus() {
    const action = client.isActive ? "αρχειοθετηθεί" : "επανέλθει στους ενεργούς";
    if (!window.confirm(`Να ${action} ο πελάτης «${client.fullName}»;`)) return;
    setBusy(true);
    try {
      await toggleClient(id);
      navigate(client.isActive ? "/archive" : "/", { replace: true });
    } catch (err) {
      setError(err.message);
      setBusy(false);
    }
  }

  function handleSaved(updated) {
    setClient(updated);
    setEditing(false);
  }

  if (!client && error) return <p role="alert">{error}</p>;
  if (!client) return <p>Φόρτωση καρτέλας…</p>;
  if (editing)
    return <ClientForm client={client} onCancel={() => setEditing(false)} onSaved={handleSaved} />;

  const back = client.isActive ? "/" : "/archive";
  const query = state?.search ? "?q=" + encodeURIComponent(state.search) : "";
  return (
    <>
      <Link to={back + query}>← {client.isActive ? "Πελάτες" : "Αρχείο πελατών"}</Link>
      <div className="heading profile">
        <h1>{client.fullName}</h1>
        <button className="text" onClick={() => setEditing(true)}>
          Επεξεργασία
        </button>
      </div>
      <div className="contact">
        {client.phone && <a href={"tel:" + client.phone}>{client.phone}</a>}
        {client.email && <a href={"mailto:" + client.email}>{client.email}</a>}
        <span>
          Μηνιαία χρέωση <strong>{client.monthlyFee} €</strong>
        </span>
      </div>
      <div className="details">
        <Payments client={client} />
        <Notes clientId={id} />
      </div>
      {error && <p role="alert">{error}</p>}
      <button className="text" disabled={busy} onClick={changeStatus}>
        {client.isActive ? "Αρχειοθέτηση πελάτη" : "Επαναφορά στους ενεργούς"}
      </button>
    </>
  );
}
