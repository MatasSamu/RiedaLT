import { useEffect, useState } from "react";
import { Link, useParams, useLocation } from "react-router-dom";
import { getDbReservation, cancelPending } from "../../services/reservationApi";
import "./Reservation.css";
export default function ReservationDetails() {
  const { id } = useParams();
  const location = useLocation();
  const [r, setR] = useState(null);
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);
  useEffect(() => { getDbReservation(id).then(setR).catch(e => setError(e.message)); }, [id]);
  async function cancel() {
    if (!window.confirm("Atšaukti neapmokėtą rezervaciją?")) return;
    setBusy(true); try { await cancelPending(id); setR(await getDbReservation(id)); } catch (e) { setError(e.message); } finally { setBusy(false); }
  }
  return <main className="page-container"><h1>Rezervacijos informacija</h1>{location.state?.message && <p role="status">{location.state.message}</p>}{error && <p className="error-message">{error}</p>}{r && <div className="reservation-card"><div className="reservation-info"><h2>{r.carName}</h2><p>{r.number}</p><p>{r.startDate} – {r.endDate}</p><p>Paėmimas: {r.pickupLocation}</p><p>Grąžinimas: {r.returnLocation}</p><p>{r.status}</p>{r.services.map(s => <p key={s.serviceId}>{s.name} × {s.quantity}: {s.totalPrice.toFixed(2)} €</p>)}<strong>{r.totalPrice.toFixed(2)} €</strong></div>{r.statusId === 5 && r.startDate >= new Date().toLocaleDateString("sv-SE") && <Link className="reservation-details-button" to={`/reservations/${r.id}/edit`}>Redaguoti</Link>}{r.statusId === 5 && <div className="reservation-actions"><Link to={`/payment?reservationId=${id}`}>Apmokėti</Link><button disabled={busy} onClick={cancel}>Atšaukti</button></div>}</div>}<Link to="/reservations">Grįžti į rezervacijas</Link></main>;
}
