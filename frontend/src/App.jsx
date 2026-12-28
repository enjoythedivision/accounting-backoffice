import { useState, useEffect } from "react";
import { BrowserRouter, Routes, Route, NavLink, Link, Navigate } from "react-router-dom";
import { getUser, logout } from "./api";
import Login from "./pages/Login";
import Clients from "./pages/Clients";
import ClientDetails from "./pages/ClientDetails";
import ClientForm from "./pages/ClientForm";

export default function App() {
  const [user, setUser] = useState();
  const [error, setError] = useState("");

  useEffect(() => {
    async function loadUser() {
      try {
        setUser(await getUser());
      } catch (err) {
        setError(err.message);
      }
    }

    loadUser();
  }, []);

  async function handleLogout() {
    try {
      await logout();
      window.location.replace("/");
    } catch (err) {
      setError(err.message);
    }
  }

  if (user === undefined && error)
    return (
      <main>
        <p role="alert">{error}</p>
        <button onClick={() => window.location.reload()}>Νέα προσπάθεια</button>
      </main>
    );

  if (user === undefined) return <main>Έλεγχος σύνδεσης…</main>;
  if (!user) return <Login setUser={setUser} />;

  return (
    <BrowserRouter>
      <header>
        <div className="bar">
          <Link className="brand" to="/">
            <img
              className="brand-logo"
              src="/logo.png"
              alt="Promousas Accounting & Consulting"
              width="274"
              height="81"
            />
          </Link>
          <nav>
            <NavLink end to="/">
              Πελάτες
            </NavLink>
            <NavLink to="/archive">Αρχείο</NavLink>
          </nav>
          <span className="username">{user.userName || user.email}</span>
          <button className="text" onClick={handleLogout}>
            Αποσύνδεση
          </button>
        </div>
      </header>
      <main>
        {error && <p role="alert">{error}</p>}
        <Routes>
          <Route path="/" element={<Clients key="active" />} />
          <Route path="/archive" element={<Clients key="archive" archived />} />
          <Route path="/clients/new" element={<ClientForm />} />
          <Route path="/clients/:id" element={<ClientDetails />} />
          <Route path="*" element={<Navigate to="/" replace />} />
        </Routes>
      </main>
    </BrowserRouter>
  );
}
