async function request(path, method = "GET", data) {
  const headers = {};
  if (method !== "GET") {
    const { token } = await request("/auth/csrf-token");
    headers["X-CSRF-TOKEN"] = token;
  }
  if (data) headers["Content-Type"] = "application/json";

  let response;
  try {
    response = await fetch("/api" + path, {
      method,
      headers,
      body: JSON.stringify(data),
      cache: "no-store",
    });
  } catch {
    throw new Error(
      "Η σύνδεση διακόπηκε. Ανανέωσε τη σελίδα για να δεις την τρέχουσα κατάσταση.",
    );
  }

  if (response.status === 429) {
    const seconds = Number(response.headers.get("Retry-After")) || 60;
    throw new Error(`Πολλά αιτήματα. Δοκίμασε ξανά σε ${seconds} δευτ.`);
  }
  if (response.status === 401) {
    if (path === "/auth/me") return null;
    if (path === "/auth/login") throw new Error("Λανθασμένο email ή κωδικός.");
    window.location.reload();
    throw new Error("Η σύνδεση έληξε.");
  }
  if (response.status === 404) throw new Error("Η εγγραφή δεν βρέθηκε.");
  if (response.status === 409) {
    const error = new Error(
      "Η πληρωμή άλλαξε ήδη. Η δική σου αλλαγή δεν αποθηκεύτηκε.",
    );
    error.status = 409;
    throw error;
  }
  if (response.status === 400)
    throw new Error(
      "Έλεγξε τα στοιχεία ή ανανέωσε τη σελίδα και δοκίμασε ξανά.",
    );
  if (!response.ok)
    throw new Error("Το αίτημα απέτυχε. Έλεγξε τη σύνδεση με τον διακομιστή.");
  if (response.headers.get("content-type")?.includes("application/json"))
    return response.json();
  if (method === "GET") throw new Error("Το API δεν είναι διαθέσιμο.");
}

export const getUser = () => request("/auth/me");
export const login = (data) => request("/auth/login", "POST", data);
export const logout = () => request("/auth/logout", "POST");

export const getClients = (active) => request("/clients?isActive=" + active);
export const getClient = (id) => request("/clients/" + id);
export const createClient = (data) => request("/clients", "POST", data);
export const updateClient = (id, data) =>
  request("/clients/" + id, "PUT", data);
export const toggleClient = (id) => request("/clients/" + id, "PATCH");

export const getNotes = (id) => request(`/clients/${id}/notes`);
export const addNote = (id, content) =>
  request(`/clients/${id}/notes`, "POST", { content });
export const deleteNote = (id, noteId) =>
  request(`/clients/${id}/notes/${noteId}`, "DELETE");

export const getPayments = (id, year) =>
  request(`/MonthlyPayment?clientId=${id}&year=${year}`);
export const updatePayment = (id, isPaid, rowVersion) =>
  request("/MonthlyPayment/" + id, "PATCH", { isPaid, rowVersion });
export const getPaymentHistory = (id) =>
  request(`/MonthlyPayment/${id}/history`);
