import { useEffect, useState } from "react";

import {
  Link,
  useNavigate,
  useLocation,
} from "react-router-dom";

import {
  getDbReservations,
} from "../../services/reservationApi";

import "./Reservation.css";
import "./ReservationPolished.css";

export default function Reservations() {
  const navigate = useNavigate();
  const location = useLocation();

  const [items, setItems] = useState([]);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);

  const paymentSuccess =
    location.state?.paymentSuccess === true;

  const paymentAmount =
    location.state?.paymentAmount;

  useEffect(() => {
    let active = true;

    getDbReservations()
      .then((data) => {
        if (active) setItems(data);
      })
      .catch((e) => {
        if (active) setError(e.message);
      })
      .finally(() => {
        if (active) setLoading(false);
      });

    return () => {
      active = false;
    };
  }, []);

  useEffect(() => {
    if (!paymentSuccess) return;

    const timer = setTimeout(() => {
      navigate("/reservations", {
        replace: true,
        state: null,
      });
    }, 8000);

    return () => clearTimeout(timer);
  }, [paymentSuccess, navigate]);

  function closeSuccess() {
    navigate("/reservations", {
      replace: true,
      state: null,
    });
  }

  return (
    <main className="page-container reservation-polished">

      <h1>Mano rezervacijos</h1>

      {paymentSuccess && (
        <div
          role="status"
          style={{
            display: "flex",
            alignItems: "flex-start",
            gap: "16px",
            padding: "20px 24px",
            margin: "20px 0 28px",
            border: "1px solid #b6d9c0",
            borderRadius: "14px",
            background: "#e8f5eb",
            color: "#28543a",
            boxShadow: "0 4px 16px rgba(40,84,58,0.06)",
          }}
        >
          <div
            style={{
              width: "40px",
              height: "40px",
              flexShrink: 0,
              display: "flex",
              alignItems: "center",
              justifyContent: "center",
              borderRadius: "50%",
              background: "#28543a",
              color: "#ffffff",
              fontSize: "24px",
              fontWeight: 700,
            }}
          >
            ✓
          </div>

          <div style={{ flex: 1 }}>
            <strong
              style={{
                display: "block",
                fontSize: "18px",
                marginBottom: "5px",
              }}
            >
              Mokėjimas sėkmingai atliktas!
            </strong>

            <p
              style={{
                margin: 0,
                fontSize: "14px",
                lineHeight: "1.6",
              }}
            >
              Jūsų rezervacija apmokėta ir patvirtinta.
            </p>

            {paymentAmount != null && (
              <p
                style={{
                  margin: "6px 0 0",
                  fontWeight: 600,
                  fontSize: "14px",
                }}
              >
                Sumokėta: {Number(paymentAmount).toFixed(2)} €
              </p>
            )}
          </div>

          <button
            type="button"
            aria-label="Uždaryti pranešimą"
            onClick={closeSuccess}
            style={{
              border: "none",
              background: "transparent",
              color: "#28543a",
              fontSize: "24px",
              lineHeight: 1,
              cursor: "pointer",
              padding: "4px",
            }}
          >
            ×
          </button>
        </div>
      )}

      {loading && <p>Kraunama...</p>}

      {error && (
        <p className="error-message">
          {error}
        </p>
      )}

      {!loading && !error && !items.length && (
        <p>Rezervacijų dar neturite.</p>
      )}

      <div className="reservation-list">

        {items.map((r) => (
          <article
            className="reservation-card"
            key={r.id}
          >
            <div className="reservation-info">

              <h2>{r.carName}</h2>

              <p>{r.number}</p>

              <p>
                {r.startDate} – {r.endDate}
              </p>

              <p>{r.status}</p>

              <strong>
                {Number(r.totalPrice).toFixed(2)} €
              </strong>

            </div>

            <div className="reservation-actions">

              <Link
                className="reservation-details-button"
                to={`/reservations/${r.id}`}
              >
                Peržiūrėti
              </Link>

              {r.statusId === 5 &&
                r.startDate >=
                  new Date().toLocaleDateString("sv-SE") && (
                  <Link
                    className="reservation-details-button"
                    to={`/reservations/${r.id}/edit`}
                  >
                    Redaguoti
                  </Link>
                )}

              {r.statusId === 5 && (
                <Link
                  className="reservation-details-button"
                  to={`/payment?reservationId=${r.id}`}
                >
                  Apmokėti
                </Link>
              )}

              {r.statusId === 5 && (
                <button
                  type="button"
                  className="reservation-details-button"
                  onClick={() =>
                    navigate(`/reservations/${r.id}`, {
                      state: {
                        cancelRequested: true,
                      },
                    })
                  }
                >
                  Atšaukti
                </button>
              )}

            </div>
          </article>
        ))}

      </div>

      <Link to="/cars">
        Peržiūrėti automobilius
      </Link>

    </main>
  );
}