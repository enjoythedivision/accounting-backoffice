import { useState } from "react";
import { login, getUser } from "../api";

export default function Login({ setUser }) {
  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  async function handleSubmit(e) {
    e.preventDefault();
    setBusy(true);
    setError("");
    try {
      await login({ email: email.trim(), password });
      const account = await getUser();
      if (!account)
        throw new Error("Η σύνδεση δεν ολοκληρώθηκε. Έλεγξε αν επιτρέπονται τα cookies.");
      setUser(account);
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  }

  return (
    <main className="login">
      <div className="brand">
        <img
          className="brand-logo"
          src="/logo.png"
          alt="Promousas Accounting & Consulting"
          width="274"
          height="81"
        />
      </div>
      <h1>Σύνδεση</h1>
      <form onSubmit={handleSubmit}>
        <label>
          Email
          <input
            type="email"
            name="email"
            value={email}
            onChange={(e) => setEmail(e.target.value)}
            autoComplete="username"
            required
          />
        </label>
        <label>
          Κωδικός πρόσβασης
          <input
            type="password"
            name="password"
            value={password}
            onChange={(e) => setPassword(e.target.value)}
            autoComplete="current-password"
            required
          />
        </label>
        {error && <p role="alert">{error}</p>}
        <button disabled={busy}>{busy ? "Σύνδεση…" : "Είσοδος"}</button>
      </form>
    </main>
  );
}
