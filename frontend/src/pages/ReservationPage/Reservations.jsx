import { useEffect, useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { getDbReservations } from "../../services/reservationApi";
import "./Reservation.css";
import "./ReservationPolished.css";
export default function Reservations() {
  const navigate = useNavigate();
  const [items, setItems] = useState([]);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);
  useEffect(() => { getDbReservations().then(setItems).catch(e => setError(e.message)).finally(() => setLoading(false)); }, []);
  return <main className="page-container reservation-polished"><h1>Mano rezervacijos</h1>{loading && <p>Kraunama...</p>}{error && <p className="error-message">{error}</p>}{!loading && !error && !items.length && <p>Rezervacijų dar neturite.</p>}
  <div className="reservation-list">{items.map(r => <article className="reservation-card" key={r.id}><div className="reservation-info"><h2>{r.carName}</h2><p>{r.number}</p><p>{r.startDate} – {r.endDate}</p><p>{r.status}</p><strong>{r.totalPrice.toFixed(2)} €</strong></div><div className="reservation-actions"><Link className="reservation-details-button" to={`/reservations/${r.id}`}>Peržiūrėti</Link>{r.statusId === 5 && r.startDate >= new Date().toLocaleDateString("sv-SE") && <Link className="reservation-details-button" to={`/reservations/${r.id}/edit`}>Redaguoti</Link>}{r.statusId === 5 && <Link className="reservation-details-button" to={`/payment?reservationId=${r.id}`}>Apmokėti</Link>}{r.statusId === 5 && <button type="button" className="reservation-details-button" onClick={() => navigate(`/reservations/${r.id}`, { state: { cancelRequested: true } })}>Atšaukti</button>}</div></article>)}</div><Link to="/cars">Peržiūrėti automobilius</Link></main>;
}
