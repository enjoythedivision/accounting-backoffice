import { useState, useEffect } from "react";
import { getPayments, togglePayment } from "../api";

const months = ["Ιανουάριος", "Φεβρουάριος", "Μάρτιος", "Απρίλιος", "Μάιος", "Ιούνιος",
  "Ιούλιος", "Αύγουστος", "Σεπτέμβριος", "Οκτώβριος", "Νοέμβριος", "Δεκέμβριος"];

function paymentDate(value) {
  // Ο SQL Server επιστρέφει το PaidAt σε UTC χωρίς ένδειξη ζώνης ώρας.
  const utc = /Z|[+-]\d\d:\d\d$/.test(value) ? value : value + "Z";
  return new Date(utc).toLocaleDateString("el-GR", { timeZone: "Europe/Athens" });
}

export default function Payments({ client }) {
  const firstYear = Number(client.billingStartDate.slice(0, 4));
  const currentYear = Number(new Date().toLocaleString("el-GR", { year: "numeric", timeZone: "Europe/Athens" }));
  const [year, setYear] = useState(currentYear);
  const [payments, setPayments] = useState(null);
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);

  useEffect(() => {
    if (year < firstYear) return;
    let active = true;
    setError("");
    setPayments(null);
    getPayments(client.id, year)
      .then(data => { if (active) setPayments(data); })
      .catch(err => { if (active) setError(err.message); });
    return () => { active = false; };
  }, [client.id, year, firstYear]);

  async function handleToggle(payment) {
    if (busy) return;
    setBusy(true);
    try {
      await togglePayment(payment.id);
      setPayments(await getPayments(client.id, year));
    } catch (err) {
      setError(err.message + " Ανανέωσε την καρτέλα πριν από άλλη αλλαγή.");
    } finally {
      setBusy(false);
    }
  }

  if (firstYear > currentYear) return <section><h2>Πληρωμές</h2>
    <p>Η παρακολούθηση χρεώσεων ξεκινά το {firstYear}.</p></section>;

  const years = [];
  for (let y = firstYear; y <= currentYear; y++) years.push(y);

  return <section>
    <h2>Πληρωμές</h2>
    <div className="years">
      {years.map(y => <button key={y} disabled={busy} aria-pressed={year === y}
        onClick={() => setYear(y)}>{y}</button>)}
    </div>
    {error && <p role="alert">{error}</p>}
    {!payments && !error && <p>Φόρτωση πληρωμών…</p>}
    {payments && <table aria-label={"Πληρωμές " + year} aria-busy={busy}>
      <thead><tr><th>Μήνας</th><th>Ποσό</th><th>Πληρώθηκε</th><th>Ημερομηνία</th></tr></thead>
      <tbody>{months.map((name, i) => {
        const payment = payments.find(p => p.month === i + 1);
        return <tr key={name}>
          <th scope="row">{name}</th>
          {payment ? <>
            <td>{payment.amount} €</td>
            <td><label className="check"><input type="checkbox" aria-label={"Πληρώθηκε ο μήνας " + name}
              checked={!!payment.paidAt} disabled={busy || !!error} onChange={() => handleToggle(payment)} /></label></td>
            <td>{payment.paidAt ? paymentDate(payment.paidAt) : "—"}</td>
          </> : <td colSpan="3" className="missing">Χωρίς χρέωση</td>}
        </tr>;
      })}</tbody>
    </table>}
  </section>;
}
