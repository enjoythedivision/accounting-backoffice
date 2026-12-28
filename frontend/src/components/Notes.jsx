import { useEffect, useState } from "react";
import { addNote, deleteNote, getNotes } from "../api";

export default function Notes({ clientId }) {
  const [notes, setNotes] = useState(null);
  const [content, setContent] = useState("");
  const [busy, setBusy] = useState(false);
  const [error, setError] = useState("");

  useEffect(() => {
    async function loadNotes() {
      try {
        const data = await getNotes(clientId);
        setNotes(data);
      } catch (err) {
        setError(err.message);
      }
    }

    loadNotes();
  }, [clientId]);

  async function handleAdd(e) {
    e.preventDefault();
    if (busy || !content.trim()) return;
    setBusy(true);
    setError("");
    try {
      const note = await addNote(clientId, content.trim());
      setNotes([note, ...notes]);
      setContent("");
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  }

  async function handleDelete(id) {
    if (!window.confirm("Να διαγραφεί οριστικά η σημείωση;")) return;
    setBusy(true);
    setError("");
    try {
      await deleteNote(clientId, id);
      setNotes(notes.filter((note) => note.id !== id));
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  }

  return (
    <section>
      <h2>Σημειώσεις</h2>
      {error && <p role="alert">{error}</p>}
      {!notes && !error && <p>Φόρτωση σημειώσεων…</p>}
      {notes && (
        <form onSubmit={handleAdd}>
          <textarea
            aria-label="Νέα σημείωση"
            placeholder="Νέα σημείωση…"
            rows="3"
            value={content}
            disabled={busy}
            onChange={(e) => setContent(e.target.value)}
          />
          <button disabled={busy || !content.trim()}>Προσθήκη</button>
        </form>
      )}
      {notes?.length === 0 && <p className="empty">Δεν υπάρχουν σημειώσεις.</p>}
      {notes?.map((note) => (
        <article key={note.id}>
          <time dateTime={note.createdAt}>{note.createdAt.split("-").reverse().join("/")}</time>
          <button className="text" disabled={busy} onClick={() => handleDelete(note.id)}>
            Διαγραφή
          </button>
          <p>{note.content}</p>
        </article>
      ))}
    </section>
  );
}
