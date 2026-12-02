import { useEffect, useState } from "react";
import { Link, useNavigate, useSearchParams } from "react-router-dom";
import { getDbReservation, payDbReservation } from "../../services/reservationApi";
import "./Payment.css";

export default function Payment() {
  const [params] = useSearchParams();
  const id = params.get("reservationId");
  const navigate = useNavigate();
  const [reservation, setReservation] = useState(null);
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);
  useEffect(() => {
    let active = true;
    if (id) getDbReservation(id).then(r => { if (active) setReservation(r); }).catch(e => { if (active) setError(e.message); });
    return () => { active = false; };
  }, [id]);
  async function pay() {
    setBusy(true); setError("");
    try { await payDbReservation(id); navigate(`/reservations/${id}`, { replace: true }); }
    catch (e) { setError(e.message); } finally { setBusy(false); }
  }
  const services = reservation?.services ?? [];
  const extras = services.reduce((sum, s) => sum + Number(s.totalPrice), 0);
  const money = n => `${Number(n).toFixed(2)} €`;
  return <main className="page-container payment-page"><div className="payment-card">
    <h1>Mokėjimas</h1>
    {error && <p className="error-message">{error}</p>}
    {!id && <p>Rezervacija nepasirinkta.</p>}
    {id && !reservation && !error && <p>Kraunama rezervacija...</p>}
    {reservation && <><h2>{reservation.carName}</h2>
      <div className="payment-row"><span>Rezervacijos numeris</span><strong>{reservation.number}</strong></div>
      <div className="payment-row"><span>Nuomos laikotarpis</span><strong>{reservation.startDate} – {reservation.endDate}</strong></div>
      <div className="payment-row"><span>Paėmimas</span><strong>{reservation.pickupLocation}</strong></div>
      <div className="payment-row"><span>Grąžinimas</span><strong>{reservation.returnLocation}</strong></div>
      <div className="payment-row"><span>Būsena</span><strong>{reservation.status}</strong></div>
      <h3>Nuomos kainos suvestinė</h3>
      <div className="payment-row"><span>Automobilio nuoma (su tarifais)</span><strong>{money(reservation.totalPrice - extras)}</strong></div>
      {services.map(s => <div className="payment-row" key={s.serviceId}><span>{s.name} × {s.quantity}</span><strong>{money(s.totalPrice)}</strong></div>)}
      <div className="payment-row"><span>Papildomos paslaugos iš viso</span><strong>{money(extras)}</strong></div>
      <div className="payment-total"><span>Galutinė kaina</span><strong>{money(reservation.totalPrice)}</strong></div>
      <p className="payment-notice">Tai demonstracinis mokėjimas. Tikri pinigai nenuskaičiuojami.</p>
      <button className="primary-button payment-button" disabled={busy || reservation.statusId !== 5} onClick={pay}>{busy ? "Vykdomas mokėjimas..." : "Sumokėti"}</button>
    </>}
    <Link className="payment-back-link" to="/reservations">Mano rezervacijos</Link></div></main>;
}
