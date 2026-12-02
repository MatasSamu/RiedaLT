import { useEffect, useState } from "react";
import { Link, useLocation, useNavigate } from "react-router-dom";
import { getCurrentUser } from "../../services/authService";
import { createReservation } from "../../services/reservationService";
import { validateDiscountCode } from "../../services/discountService";
import { getCars } from "../../services/carService";
import {
  calculatePrice,
  applyPriceDiscount,
} from "../../services/pricingService";
import PriceSummary from "../../components/PriceSummary";
import "./Payment.css";

function Payment() {
  const location = useLocation();
  const navigate = useNavigate();

  const reservation = location.state;

  const [price, setPrice] = useState(null);
  const [discountAmount, setDiscountAmount] = useState(0);
  const [error, setError] = useState("");
  const [priceError, setPriceError] = useState("");
  const [loading, setLoading] = useState(true);
  const [isPaying, setIsPaying] = useState(false);

  useEffect(() => {
    if (
      !reservation?.carId ||
      !reservation?.startDate ||
      !reservation?.endDate
    ) {
      return;
    }

    let active = true;

    async function loadPrice() {
      try {
        const result = await calculatePrice({
          carId: reservation.carId,
          startDate: reservation.startDate,
          endDate: reservation.endDate,
          services: reservation.services || [],
        });

        const discount = reservation.discountCode
          ? validateDiscountCode(reservation.discountCode)
          : null;

        if (active) {
          setPrice(result);
          setDiscountAmount(Number(discount?.amount || 0));
        }
      } catch (err) {
        if (active) {
          setPriceError(err.message);
        }
      } finally {
        if (active) {
          setLoading(false);
        }
      }
    }

    loadPrice();

    return () => {
      active = false;
    };
  }, [reservation]);

  if (!reservation?.carId || !reservation?.startDate || !reservation?.endDate) {
    return (
      <main className="page-container">
        <h1>Mokėjimo informacija nerasta</h1>

        <p>Pirmiausia pasirinkite automobilį ir nuomos datas.</p>

        <Link to="/cars">Grįžti į automobilius</Link>
      </main>
    );
  }

  const car = getCars().find((item) => item.id === Number(reservation.carId));

  const totalPrice = price
    ? applyPriceDiscount(price.totalPrice, discountAmount)
    : 0;

  const priceChanged = price !== null && reservation.totalPrice !== totalPrice;

  async function handlePayment(event) {
    event.preventDefault();
    setError("");

    if (isPaying || loading || !price || priceChanged) {
      return;
    }

    setIsPaying(true);

    try {
      const user = getCurrentUser();

      if (!user || user.role !== "customer") {
        throw new Error("Norėdami sumokėti, prisijunkite kaip klientas.");
      }

      await createReservation({
        userId: user.id,
        carId: reservation.carId,
        startDate: reservation.startDate,
        endDate: reservation.endDate,
        services: reservation.services || [],
        discountCode: reservation.discountCode || "",
        expectedTotalPrice: totalPrice,
      });

      navigate("/reservations", { replace: true });
    } catch (err) {
      setError(err.message);
      setIsPaying(false);
    }
  }

  return (
    <main className="page-container payment-page">
      <div className="page-heading">
        <div>
          <p className="home-subtitle">REZERVACIJOS APMOKĖJIMAS</p>

          <h1>Mokėjimas</h1>

          <p className="page-description">
            Patikrinkite rezervacijos informaciją ir patvirtinkite mokėjimą.
          </p>
        </div>
      </div>

      <div className="payment-card">
        <h2>Rezervacijos informacija</h2>

        <div className="payment-row">
          <span>Automobilis</span>

          <strong>{car ? `${car.brand} ${car.model}` : "Nerastas"}</strong>
        </div>

        <div className="payment-row">
          <span>Nuomos pradžia</span>
          <strong>{reservation.startDate}</strong>
        </div>

        <div className="payment-row">
          <span>Nuomos pabaiga</span>
          <strong>{reservation.endDate}</strong>
        </div>

        {reservation.discountCode && (
          <div className="payment-row">
            <span>Nuolaidos kodas</span>
            <strong>{reservation.discountCode}</strong>
          </div>
        )}

        {loading && <p>Tikrinama nuomos kaina...</p>}

        <PriceSummary price={price} discountAmount={discountAmount} />

        {priceChanged && (
          <p className="error-message">
            Nuomos kaina pasikeitė. Grįžkite į rezervacijos formą ir
            patvirtinkite naują kainą.
          </p>
        )}

        <div className="payment-total">
          <span>Mokėtina suma</span>
          <strong>{price ? `${totalPrice.toFixed(2)} €` : "–"}</strong>
        </div>

        <form onSubmit={handlePayment}>
          <h3>Mokėjimo informacija</h3>

          <p className="payment-notice">
            Tai demonstracinis mokėjimas. Tikri pinigai nebus nuskaičiuoti.
            Banko kortelės duomenų įvesti nereikia.
          </p>

          {priceError && <p className="error-message">{priceError}</p>}

          {error && <p className="error-message">{error}</p>}

          <button
            type="submit"
            className="primary-button payment-button"
            disabled={
              isPaying ||
              loading ||
              !!priceError ||
              !car ||
              !price ||
              priceChanged
            }
          >
            {isPaying ? "Vykdoma..." : `Sumokėti ${totalPrice.toFixed(2)} €`}
          </button>
        </form>

        <Link
          to={`/reservations/new?carId=${reservation.carId}`}
          className="payment-back-link"
        >
          Grįžti į rezervacijos formą
        </Link>
      </div>
    </main>
  );
}

export default Payment;
