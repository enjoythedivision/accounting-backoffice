import { useState } from "react";
import { login, getUser } from "../api";

export default function Login({ setUser }) {
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  async function handleSubmit(e) {
    e.preventDefault();
    const form = new FormData(e.currentTarget);
    setBusy(true);
    setError("");
    try {
      await login({ email: form.get("email").trim(), password: form.get("password") });
      const account = await getUser();
      if (!account) throw new Error("Η σύνδεση δεν ολοκληρώθηκε. Έλεγξε αν επιτρέπονται τα cookies.");
      setUser(account);
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  }

  return <main className="login">
    <div className="brand">Promousas</div>
    <h1>Σύνδεση</h1>
    <form onSubmit={handleSubmit}>
      <label>Email<input type="email" name="email" autoComplete="username" required /></label>
      <label>Κωδικός πρόσβασης<input type="password" name="password" autoComplete="current-password" required /></label>
      {error && <p role="alert">{error}</p>}
      <button disabled={busy}>{busy ? "Σύνδεση…" : "Είσοδος"}</button>
    </form>
  </main>;
}
