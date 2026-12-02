import { Link, useNavigate, useParams } from "react-router-dom";
import { useEffect, useState } from "react";
import { getCars } from "../../services/carService";
import { checkAvailability, getDbReservation, updateDbReservation } from "../../services/reservationApi";

import { getCurrentUser } from "../../services/authService";
import {
  getAvailableServices,
  calculatePrice,

} from "../../services/pricingService";
import AdditionalServices from "../../components/AdditionalServices";
import PriceSummary from "../../components/PriceSummary";
import "./Reservation.css";
import "./ReservationForm.css";

function getTodayDate() {
  const today = new Date();

  return [
    today.getFullYear(),
    String(today.getMonth() + 1).padStart(2, "0"),
    String(today.getDate()).padStart(2, "0"),
  ].join("-");
}

function ReservationEdit() {
  const { id } = useParams();
  const [reservation, setReservation] = useState(null);
  const navigate = useNavigate();

  const carId = reservation?.carId;
  const car = getCars().find((item) => item.id === carId) || (reservation ? { brand: reservation.carName, model: "", pricePerDay: (reservation.totalPrice - reservation.services.reduce((sum, item) => sum + item.totalPrice, 0)) / Math.max(1, (Date.parse(reservation.endDate) - Date.parse(reservation.startDate)) / 86400000) } : null);

  const [startDate, setStartDate] = useState("");
  const [endDate, setEndDate] = useState("");

  const [availableServices, setAvailableServices] = useState([]);
  const [selectedServices, setSelectedServices] = useState({});
  const [servicesLoading, setServicesLoading] = useState(true);
  const [servicesError, setServicesError] = useState("");

  const [pickupLocation, setPickupLocation] = useState("Kaunas");
  const [returnLocation, setReturnLocation] = useState("Kaunas");
  const [submitting, setSubmitting] = useState(false);
  const [price, setPrice] = useState(null);
  const [calculating, setCalculating] = useState(false);
  const [error, setError] = useState("");

  const today = getTodayDate();

  useEffect(() => {
    getAvailableServices()
      .then(setAvailableServices)
      .catch((err) => setServicesError(err.message))
      .finally(() => setServicesLoading(false));
  }, []);

  useEffect(() => {
    let active = true;
    getDbReservation(id).then(r => {
      if (!active) return;
      setReservation(r);
      setStartDate(r.startDate); setEndDate(r.endDate);
      setPickupLocation(r.pickupLocation); setReturnLocation(r.returnLocation);
      setSelectedServices(Object.fromEntries(r.services.map(s => [s.serviceId, s.quantity])));
    }).catch(err => { if (active) setError(err.message); });
    return () => { active = false; };
  }, [id]);

  const validDates =
    startDate && endDate && startDate >= today && endDate > startDate;

  const rentalDays = validDates
    ? (new Date(`${endDate}T00:00:00Z`) - new Date(`${startDate}T00:00:00Z`)) /
      86400000
    : 0;

  const [carIsReserved, setCarIsReserved] = useState(false);
  const totalPrice = price?.totalPrice || 0;
  function resetPrice() {
    setPrice(null);
    setCarIsReserved(false);
    setError("");
  }

  function handleServiceChange(serviceId, quantity) {
    const service = availableServices.find((item) => item.id === serviceId);

    if (
      !service ||
      !Number.isInteger(quantity) ||
      quantity < 0 ||
      quantity > service.maxQuantity
    ) {
      return;
    }

    setSelectedServices((previous) => ({
      ...previous,
      [serviceId]: quantity,
    }));

    resetPrice();
  }

  function getSelectedServices() {
    return Object.entries(selectedServices)
      .filter(([, quantity]) => quantity > 0)
      .map(([serviceId, quantity]) => ({
        serviceId: Number(serviceId),
        quantity,
      }));
  }

  async function handleCalculatePrice() {
    setError("");
    setPrice(null);

    if (!validDates) {
      setError("Pasirinkite tinkamą nuomos laikotarpį.");
      return;
    }



    setCalculating(true);

    try {
      const availability = await checkAvailability(carId, startDate, endDate, id);
      setCarIsReserved(!availability.available);
      if (!availability.available) throw new Error("Automobilis pasirinktomis datomis nepasiekiamas.");
      const result = await calculatePrice({
        carId,
        startDate,
        endDate,
        services: getSelectedServices(),
      });

      setPrice(result);
    } catch (err) {
      setError(err.message);
    } finally {
      setCalculating(false);
    }
  }

  async function handleSubmit(event) {
    event.preventDefault();
    if (submitting) return;
    setSubmitting(true);
    setError("");

    try {
      const user = getCurrentUser();

      if (!user || user.role !== "customer") {
        throw new Error("Norėdami rezervuoti, prisijunkite kaip klientas.");
      }

      if (!validDates) {
        throw new Error("Neteisingos nuomos datos.");
      }

      if (carIsReserved) {
        throw new Error("Automobilis pasirinktomis datomis rezervuotas.");
      }

      if (!price) {
        throw new Error("Pirmiausia apskaičiuokite nuomos kainą.");
      }

      await updateDbReservation(id, { carId, startDate, endDate,
        pickupLocation, returnLocation, services: getSelectedServices(), expectedTotalPrice: totalPrice });
      navigate(`/reservations/${id}`, { state: { message: "Rezervacija sėkmingai atnaujinta." } });
    } catch (err) {
      setError(err.message);
    } finally { setSubmitting(false); }
  }

  if (!reservation || reservation.statusId !== 5 || reservation.startDate < today) {
    return (
      <main className="page-container">
        <h1>Rezervacijos redagavimas</h1>
        <p>{error || (reservation ? "Rezervacijos redaguoti negalima." : "Kraunama...")}</p>
        <Link to={`/reservations/${id}`}>Grįžti į rezervaciją</Link>
      </main>
    );
  }

  return (
    <main className="page-container reservation-booking">
      <Link to={`/reservations/${id}`} className="booking-back-link">
        ← Grįžti į rezervaciją
      </Link>

      <div className="booking-heading">
        <span>AUTOMOBILIO NUOMA</span>

        <h1>Rezervacijos redagavimas</h1>

        <p>
          Pasirinkite nuomos laikotarpį, papildomas paslaugas ir apskaičiuokite
          galutinę kainą.
        </p>
      </div>

      <div className="booking-layout">
        <form onSubmit={handleSubmit} className="booking-form">
          <section className="booking-section">
            <div className="booking-section-heading">
              <span className="booking-step">01</span>

              <div>
                <h2>Nuomos laikotarpis</h2>
                <p>Pasirinkite automobilio nuomos datas.</p>
              </div>
            </div>

            <div className="booking-date-grid">
              <div className="booking-field">
                <label htmlFor="startDate">Nuomos pradžia</label>

                <input
                  type="date"
                  id="startDate"
                  min={today}
                  required
                  disabled={calculating || submitting}
                  value={startDate}
                  onChange={(event) => {
                    const value = event.target.value;

                    setStartDate(value);

                    if (endDate && value >= endDate) {
                      setEndDate("");
                    }

                    resetPrice();
                  }}
                />
              </div>

              <div className="booking-field">
                <label htmlFor="endDate">Nuomos pabaiga</label>

                <input
                  type="date"
                  id="endDate"
                  min={startDate || today}
                  required
                  disabled={calculating || submitting}
                  value={endDate}
                  onChange={(event) => {
                    setEndDate(event.target.value);
                    resetPrice();
                  }}
                />
              </div>
            </div>

            {validDates && (
              <div className="booking-duration">
                Nuomos trukmė: <strong>{rentalDays} par.</strong>
              </div>
            )}

            {carIsReserved && (
              <p className="booking-error">
                Šis automobilis pasirinktomis datomis jau rezervuotas.
              </p>
            )}
          </section>

          <section className="booking-section">
            <div className="booking-section-heading">
              <span className="booking-step">02</span>

              <div>
                <h2>Pritaikykite nuomą savo poreikiams</h2>
                <p>Pasirinkite papildomą įrangą ir paslaugas.</p>
              </div>
            </div>

            {servicesLoading && <p>Kraunamos papildomos paslaugos...</p>}

            {servicesError && <p className="booking-error">{servicesError}</p>}

            {!servicesLoading &&
              !servicesError &&
              (availableServices.length > 0 ? (
                <AdditionalServices
                  services={availableServices}
                  selectedServices={selectedServices}
                  onChange={handleServiceChange}
                  rentalDays={rentalDays}
                  disabled={calculating || submitting}
                />
              ) : (
                <p>Papildomų paslaugų nėra.</p>
              ))}
          </section>

          <section className="booking-section">
            <div className="booking-section-heading">
              <span className="booking-step">03</span>
              <div><h2>Paėmimo ir grąžinimo vietos</h2><p>Pasirinkite, kuriuose miestuose pradėsite ir baigsite kelionę.</p></div>
            </div>
            <div className="booking-date-grid">
              <div className="booking-location-card booking-field">
                <label htmlFor="pickupLocation">Paėmimo vieta</label>
                <select id="pickupLocation" value={pickupLocation} disabled={submitting || calculating} onChange={e => setPickupLocation(e.target.value)}>
                  {["Kaunas", "Vilnius", "Klaipėda"].map(city => <option key={city}>{city}</option>)}
                </select>
                <small>Čia atsiimsite automobilį.</small>
              </div>
              <div className="booking-location-card booking-field">
                <label htmlFor="returnLocation">Grąžinimo vieta</label>
                <select id="returnLocation" value={returnLocation} disabled={submitting || calculating} onChange={e => setReturnLocation(e.target.value)}>
                  {["Kaunas", "Vilnius", "Klaipėda"].map(city => <option key={city}>{city}</option>)}
                </select>
                <small>Čia grąžinsite automobilį.</small>
              </div>
            </div>
            <div className="booking-location-route"><strong>{pickupLocation}</strong><span>→</span><strong>{returnLocation}</strong></div>
          </section>
          <section className="booking-section">
            <div className="booking-section-heading">
              <span className="booking-step">04</span>

              <div>
                <h2>Pakeitimų patvirtinimas</h2>

                <p>Apskaičiuokite kainą prieš tęsdami rezervaciją.</p>
              </div>
            </div>

            <button
              type="button"
              className="booking-calculate-button"
              disabled={
                !validDates ||
                carIsReserved ||
                calculating || submitting ||
                servicesLoading ||
                !!servicesError
              }
              onClick={handleCalculatePrice}
            >
              {calculating ? "Skaičiuojama..." : "Apskaičiuoti kainą"}
            </button>

            {!price && <p className="booking-sidebar-note">Kainos suvestinė bus rodoma apskaičiavus kainą.</p>}
            <p>Esama rezervacijos kaina: <strong>{reservation.totalPrice.toFixed(2)} €</strong></p>
            <PriceSummary price={price} discountAmount={0} />

            {error && <p className="booking-error">{error}</p>}

            <button
              type="submit"
              className="booking-confirm-button"
              disabled={!price || !validDates || carIsReserved || calculating || submitting}
            >
              {price
                ? `Išsaugoti pakeitimus · ${totalPrice.toFixed(2)} €`
                : "Išsaugoti pakeitimus"}
            </button>
          </section>
        </form>

        <aside className="booking-sidebar">
          <div className="booking-car-card">
            {car.image && (
              <img src={car.image} alt={`${car.brand} ${car.model}`} />
            )}

            <div className="booking-car-content">
              <span className="booking-car-label">PASIRINKTAS AUTOMOBILIS</span>

              <h2>
                {car.brand} {car.model}
              </h2>

              <div className="booking-car-specs">
                <span>{car.year} m.</span>

                {car.fuelType && <span>{car.fuelType}</span>}

                {car.gearbox && <span>{car.gearbox}</span>}

                {car.seatCount && <span>{car.seatCount} vietos</span>}
              </div>

              <div className="booking-car-price">
                <strong>
                  {Number(price?.baseDailyPrice ?? car.pricePerDay).toFixed(2)}{" "}
                  €
                </strong>

                <span>/ para</span>
              </div>

              <div className="booking-sidebar-dates">
                <div>
                  <span>Nuomos pradžia</span>
                  <strong>{startDate || "Nepasirinkta"}</strong>
                </div>

                <div>
                  <span>Nuomos pabaiga</span>
                  <strong>{endDate || "Nepasirinkta"}</strong>
                </div>
              </div>

              <div className="booking-sidebar-dates"><div><span>Paėmimas</span><strong>{pickupLocation}</strong></div><div><span>Grąžinimas</span><strong>{returnLocation}</strong></div></div>
              <div className="booking-sidebar-total">
                <span>Galutinė kaina</span>

                <strong>{price ? `${totalPrice.toFixed(2)} €` : "–"}</strong>
              </div>

              {!price && (
                <p className="booking-sidebar-note">
                  Galutinė kaina bus pateikta pasirinkus nuomos datas ir
                  apskaičiavus kainą.
                </p>
              )}
            </div>
          </div>

          <div className="booking-info-card">
            <h3>Informacija apie kainodarą</h3>

            <p>
              Galutinė nuomos kaina priklauso nuo nuomos laikotarpio, sezoninių
              tarifų ir pasirinktų papildomų paslaugų.
            </p>

            <div>
              <span>Vasaros tarifas</span>
              <strong>+20%</strong>
            </div>

            <div>
              <span>Žiemos tarifas</span>
              <strong>+10%</strong>
            </div>

            <div>
              <span>Šventinės dienos tarifas</span>
              <strong>+25%</strong>
            </div>

            <p>
              Sutampantys sezoniniai ir šventiniai koeficientai dauginami
              tarpusavyje.
            </p>
          </div>
        </aside>
      </div>
    </main>
  );
}

export default ReservationEdit;
