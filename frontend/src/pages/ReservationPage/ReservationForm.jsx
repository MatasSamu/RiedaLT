import { useSearchParams, Link, useNavigate } from "react-router-dom";
import { useEffect, useState } from "react";
import { getCars } from "../../services/carService";
import { isCarReserved } from "../../services/reservationService";
import { validateDiscountCode } from "../../services/discountService";
import { getCurrentUser } from "../../services/authService";
import {
  getAvailableServices,
  calculatePrice,
  applyPriceDiscount,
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

function ReservationForm() {
  const [searchParams] = useSearchParams();
  const navigate = useNavigate();

  const carId = Number(searchParams.get("carId"));
  const car = getCars().find((item) => item.id === carId);

  const [startDate, setStartDate] = useState("");
  const [endDate, setEndDate] = useState("");

  const [availableServices, setAvailableServices] = useState([]);
  const [selectedServices, setSelectedServices] = useState({});
  const [servicesLoading, setServicesLoading] = useState(true);
  const [servicesError, setServicesError] = useState("");

  const [discountCode, setDiscountCode] = useState("");
  const [appliedDiscount, setAppliedDiscount] = useState(null);
  const [discountMessage, setDiscountMessage] = useState("");
  const [discountError, setDiscountError] = useState("");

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

  const validDates =
    startDate && endDate && startDate >= today && endDate > startDate;

  const rentalDays = validDates
    ? (new Date(`${endDate}T00:00:00Z`) - new Date(`${startDate}T00:00:00Z`)) /
      86400000
    : 0;

  const carIsReserved = isCarReserved(carId, startDate, endDate);

  const discountAmount = Number(appliedDiscount?.amount || 0);

  const totalPrice = price
    ? applyPriceDiscount(price.totalPrice, discountAmount)
    : 0;

  function resetPrice() {
    setPrice(null);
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

  function handleApplyDiscount() {
    setDiscountError("");
    setDiscountMessage("");
    setAppliedDiscount(null);

    try {
      const discount = validateDiscountCode(discountCode);

      setAppliedDiscount(discount);
      setDiscountCode(discount.code);

      setDiscountMessage(`Pritaikyta ${discount.amount}% nuolaida.`);
    } catch (err) {
      setDiscountError(err.message);
    }
  }

  function handleRemoveDiscount() {
    setAppliedDiscount(null);
    setDiscountCode("");
    setDiscountMessage("");
    setDiscountError("");
  }

  async function handleCalculatePrice() {
    setError("");
    setPrice(null);

    if (!validDates) {
      setError("Pasirinkite tinkamą nuomos laikotarpį.");
      return;
    }

    if (carIsReserved) {
      setError("Automobilis pasirinktomis datomis rezervuotas.");
      return;
    }

    setCalculating(true);

    try {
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

  function handleSubmit(event) {
    event.preventDefault();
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

      navigate("/payment", {
        state: {
          carId,
          startDate,
          endDate,
          services: getSelectedServices(),
          discountCode: appliedDiscount?.code || "",
          totalPrice,
        },
      });
    } catch (err) {
      setError(err.message);
    }
  }

  if (!car) {
    return (
      <main className="page-container">
        <h1>Automobilis nerastas</h1>
        <Link to="/cars">Grįžti į automobilius</Link>
      </main>
    );
  }

  return (
    <main className="page-container reservation-booking">
      <Link to="/cars" className="booking-back-link">
        ← Grįžti į automobilius
      </Link>

      <div className="booking-heading">
        <span>AUTOMOBILIO NUOMA</span>

        <h1>Jūsų rezervacija</h1>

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
                  disabled={calculating}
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
                  disabled={calculating}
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
                  disabled={calculating}
                />
              ) : (
                <p>Papildomų paslaugų nėra.</p>
              ))}
          </section>

          <section className="booking-section">
            <div className="booking-section-heading">
              <span className="booking-step">03</span>

              <div>
                <h2>Nuolaidos kodas</h2>
                <p>Turite nuolaidos kodą? Pritaikykite jį čia.</p>
              </div>
            </div>

            <div className="booking-discount-field">
              <input
                type="text"
                aria-label="Nuolaidos kodas"
                placeholder="Įveskite nuolaidos kodą"
                value={discountCode}
                disabled={!!appliedDiscount}
                onChange={(event) => {
                  setDiscountCode(event.target.value);
                  setDiscountError("");
                }}
              />

              {appliedDiscount ? (
                <button type="button" onClick={handleRemoveDiscount}>
                  Pašalinti
                </button>
              ) : (
                <button
                  type="button"
                  disabled={!discountCode.trim()}
                  onClick={handleApplyDiscount}
                >
                  Taikyti
                </button>
              )}
            </div>

            {discountMessage && (
              <p className="booking-success">{discountMessage}</p>
            )}

            {discountError && <p className="booking-error">{discountError}</p>}
          </section>

          <section className="booking-section">
            <div className="booking-section-heading">
              <span className="booking-step">04</span>

              <div>
                <h2>Rezervacijos patvirtinimas</h2>

                <p>Apskaičiuokite kainą prieš tęsdami rezervaciją.</p>
              </div>
            </div>

            <button
              type="button"
              className="booking-calculate-button"
              disabled={
                !validDates ||
                carIsReserved ||
                calculating ||
                servicesLoading ||
                !!servicesError
              }
              onClick={handleCalculatePrice}
            >
              {calculating ? "Skaičiuojama..." : "Apskaičiuoti kainą"}
            </button>

            <PriceSummary price={price} discountAmount={discountAmount} />

            {error && <p className="booking-error">{error}</p>}

            <button
              type="submit"
              className="booking-confirm-button"
              disabled={!price || !validDates || carIsReserved || calculating}
            >
              {price
                ? `Tęsti rezervaciją · ${totalPrice.toFixed(2)} €`
                : "Tęsti rezervaciją"}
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

export default ReservationForm;
