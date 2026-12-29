import { useState, useEffect } from "react";
import { getPaymentHistory, getPayments, updatePayment } from "../api";

const months = [
  "Ιανουάριος",
  "Φεβρουάριος",
  "Μάρτιος",
  "Απρίλιος",
  "Μάιος",
  "Ιούνιος",
  "Ιούλιος",
  "Αύγουστος",
  "Σεπτέμβριος",
  "Οκτώβριος",
  "Νοέμβριος",
  "Δεκέμβριος",
];

const timeZone = "Europe/Athens";
const yearFormat = new Intl.DateTimeFormat("el-GR", { year: "numeric", timeZone });

function paymentDate(value) {
  if (!value) return "—";

  const utc = value.endsWith("Z") ? value : value + "Z";
  return new Date(utc).toLocaleDateString("el-GR", { timeZone });
}

function historyDate(value) {
  const utc = /(?:Z|[+-]\d{2}:\d{2})$/.test(value) ? value : value + "Z";
  return new Date(utc).toLocaleString("el-GR", { timeZone });
}

export default function Payments({ client }) {
  const firstYear = Number(client.billingStartDate.slice(0, 4));
  const currentYear = Number(yearFormat.format());
  const [year, setYear] = useState(currentYear);
  const [payments, setPayments] = useState(null);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");
  const [busy, setBusy] = useState(false);
  const [historyId, setHistoryId] = useState(null);
  const [history, setHistory] = useState(null);
  const [historyError, setHistoryError] = useState("");
  const [historyBusy, setHistoryBusy] = useState(false);

  useEffect(() => {
    if (year < firstYear) return;
    let active = true;
    async function loadPayments() {
      try {
        const data = await getPayments(client.id, year);
        if (active) setPayments(data);
      } catch (err) {
        if (active) setError(err.message);
      }
    }

    loadPayments();

    return () => {
      active = false;
    };
  }, [client.id, year, firstYear]);

  function changeYear(selectedYear) {
    if (selectedYear === year) return;
    setError("");
    setNotice("");
    setHistoryId(null);
    setPayments(null);
    setYear(selectedYear);
  }

  async function handlePayment(payment, isPaid) {
    if (busy) return;
    setBusy(true);
    setNotice("");
    try {
      try {
        await updatePayment(payment.id, isPaid, payment.rowVersion);
      } catch (err) {
        if (err.status !== 409) throw err;
        setNotice(err.message);
      }
      setPayments(await getPayments(client.id, year));
      if (historyId === payment.id) await handleHistory(payment.id);
    } catch (err) {
      setError(err.message + " Ανανέωσε την καρτέλα πριν από άλλη αλλαγή.");
    } finally {
      setBusy(false);
    }
  }

  async function handleHistory(paymentId) {
    setHistoryId(paymentId);
    setHistory(null);
    setHistoryError("");
    setHistoryBusy(true);
    try {
      setHistory(await getPaymentHistory(paymentId));
    } catch (err) {
      setHistoryError(err.message);
    } finally {
      setHistoryBusy(false);
    }
  }

  if (firstYear > currentYear) {
    return (
      <section>
        <h2>Πληρωμές</h2>
        <p>Η παρακολούθηση χρεώσεων ξεκινά το {firstYear}.</p>
      </section>
    );
  }

  const years = [];
  for (let y = firstYear; y <= currentYear; y++) years.push(y);

  return (
    <section>
      <h2>Πληρωμές</h2>
      <div className="years">
        {years.map((y) => (
          <button key={y} disabled={busy || historyBusy} aria-pressed={year === y} onClick={() => changeYear(y)}>
            {y}
          </button>
        ))}
      </div>
      {error && <p role="alert">{error}</p>}
      {notice && <p role="status">{notice}</p>}
      {!payments && !error && <p>Φόρτωση πληρωμών…</p>}
      {payments && (
        <table aria-label={"Πληρωμές " + year} aria-busy={busy}>
          <thead>
            <tr>
              <th>Μήνας</th>
              <th>Ποσό</th>
              <th>Πληρώθηκε</th>
              <th>Ημερομηνία</th>
            </tr>
          </thead>
          <tbody>
            {months.map((name, i) => {
              const payment = payments.find((p) => p.month === i + 1);
              return (
                <tr key={name}>
                  <th scope="row">{name}</th>
                  {payment ? (
                    <>
                      <td>{payment.amount} €</td>
                      <td>
                        <label className="check">
                          <input
                            type="checkbox"
                            aria-label={"Πληρώθηκε ο μήνας " + name}
                            checked={payment.paidAt !== null}
                            disabled={busy || historyBusy || error !== ""}
                            onChange={(e) => handlePayment(payment, e.target.checked)}
                          />
                        </label>
                      </td>
                      <td>
                        {paymentDate(payment.paidAt)}
                        <button
                          className="text audit-button"
                          aria-label={`Ιστορικό ${name} ${year}`}
                          disabled={historyBusy || busy}
                          onClick={() => handleHistory(payment.id)}
                        >
                          Ιστορικό
                        </button>
                      </td>
                    </>
                  ) : (
                    <td colSpan="3" className="missing">
                      Χωρίς χρέωση
                    </td>
                  )}
                </tr>
              );
            })}
          </tbody>
        </table>
      )}
      {historyId && (
        <section className="audit-history" aria-live="polite">
          <div className="audit-heading">
            <h2>Ιστορικό αλλαγών πληρωμής</h2>
            <button className="text" onClick={() => setHistoryId(null)}>Κλείσιμο</button>
          </div>
          {historyBusy && <p>Φόρτωση ιστορικού…</p>}
          {historyError && <p role="alert">{historyError}</p>}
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
      )}
    </section>
  );
}
