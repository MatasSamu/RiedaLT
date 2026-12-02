import { useEffect, useState } from "react";
import { Link, useParams, useLocation } from "react-router-dom";
import { getDbReservation, cancelPending } from "../../services/reservationApi";
import "./Reservation.css";
import "./ReservationPolished.css";
export default function ReservationDetails() {
  const { id } = useParams();
  const location = useLocation();
  const [r, setR] = useState(null);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const [confirmCancel, setConfirmCancel] = useState(Boolean(location.state?.cancelRequested));
  const [busy, setBusy] = useState(false);
  useEffect(() => { getDbReservation(id).then(setR).catch(e => setError(e.message)); }, [id]);
  async function cancel() {
    if (busy || r?.statusId !== 5) return;
    setError("");
    setBusy(true);
    try {
      const result = await cancelPending(id);
      setR(previous => ({ ...previous, statusId: 4, status: "Atšaukta" }));
      setConfirmCancel(false);
      setMessage(result.message);
    } catch (e) { setError(e.message); } finally { setBusy(false); }
  }
  return <main className="page-container reservation-polished"><h1>Rezervacijos informacija</h1>{(message || location.state?.message) && <p role="status">{message || location.state.message}</p>}{error && <p className="error-message">{error}</p>}{r && <div className="reservation-card"><div className="reservation-info"><h2>{r.carName}</h2><p>{r.number}</p><p>{r.startDate} – {r.endDate}</p><p>Paėmimas: {r.pickupLocation}</p><p>Grąžinimas: {r.returnLocation}</p><p>{r.status}</p>{r.services.map(s => <p key={s.serviceId}>{s.name} × {s.quantity}: {s.totalPrice.toFixed(2)} €</p>)}<strong>{r.totalPrice.toFixed(2)} €</strong></div><div className="reservation-actions">{r.statusId === 5 && r.startDate >= new Date().toLocaleDateString("sv-SE") && <Link className="reservation-details-button" to={`/reservations/${r.id}/edit`}>Redaguoti</Link>}{r.statusId === 5 && <><Link to={`/payment?reservationId=${id}`}>Apmokėti</Link><button type="button" disabled={busy} onClick={() => setConfirmCancel(true)}>Atšaukti</button></>}</div>{r.statusId === 5 && confirmCancel && <div className="reservation-cancel-overlay"><section className="reservation-cancel-dialog" role="dialog" aria-modal="true" aria-label="Atšaukimo patvirtinimas"><h3>Atšaukti rezervaciją?</h3><p>Rezervacija {r.number} bus atšaukta. Šio veiksmo atšaukti negalėsite.</p><div className="reservation-actions"><button type="button" disabled={busy} onClick={cancel}>{busy ? "Atšaukiama..." : "Patvirtinti atšaukimą"}</button><button type="button" disabled={busy} onClick={() => setConfirmCancel(false)}>Grįžti</button></div>{error && <p className="error-message" role="alert">{error}</p>}</section></div>}</div>}<Link to="/reservations">Grįžti į rezervacijas</Link></main>;
}
