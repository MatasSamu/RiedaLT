import { useEffect, useState } from "react";
import {
  Link,
  useNavigate,
  useSearchParams,
} from "react-router-dom";

import {
  getDbReservation,
  previewDbDiscount,
} from "../../services/reservationApi";

import {
  createStripeCheckout,
  confirmStripePayment,
} from "../../services/stripeService";

import "./Payment.css";

const pendingConfirmations = new Map();

function confirmOnce(id, sessionId) {
  const key = `${id}:${sessionId || "recover"}`;

  if (!pendingConfirmations.has(key)) {
    const promise = confirmStripePayment(id, sessionId)
      .finally(() => {
        pendingConfirmations.delete(key);
      });

    pendingConfirmations.set(key, promise);
  }

  return pendingConfirmations.get(key);
}

export default function Payment() {
  const [params] = useSearchParams();
  const id = params.get("reservationId");
  const sessionId = params.get("session_id");
  const cancelled = params.get("cancelled");
  const navigate = useNavigate();

  const storageKey = `riedalt-stripe-pending-${id}`;

  const shouldConfirm = Boolean(
    id &&
    cancelled !== "true" &&
    (
      sessionId ||
      sessionStorage.getItem(storageKey)
    )
  );

  const [reservation, setReservation] = useState(null);
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);
  const [confirming, setConfirming] =
    useState(shouldConfirm);

  const [confirmationFailed, setConfirmationFailed] =
    useState(false);

  const [code, setCode] = useState("");
  const [discount, setDiscount] = useState(null);
  const [discountError, setDiscountError] = useState("");
  const [checking, setChecking] = useState(false);

  const locked = busy || checking || confirming;

  useEffect(() => {
    let active = true;

    if (id) {
      getDbReservation(id)
        .then((r) => {
          if (active) setReservation(r);
        })
        .catch((e) => {
          if (active) setError(e.message);
        });
    }

    return () => {
      active = false;
    };
  }, [id]);

  useEffect(() => {
    if (cancelled === "true") {
      sessionStorage.removeItem(storageKey);
      return;
    }

    if (!shouldConfirm) return;

    let active = true;

    confirmOnce(id, sessionId)
      .then((result) => {
        if (!active) return;

        sessionStorage.removeItem(storageKey);

        navigate("/reservations", {
          replace: true,
          state: {
            paymentSuccess: true,
            paymentAmount: result.amount,
          },
        });
      })
      .catch((e) => {
        if (!active) return;

        setError(e.message);
        setConfirmationFailed(true);
      })
      .finally(() => {
        if (active) setConfirming(false);
      });

    return () => {
      active = false;
    };
  }, [
    id,
    sessionId,
    cancelled,
    navigate,
    storageKey,
    shouldConfirm,
  ]);

  async function applyDiscount(e) {
    e.preventDefault();

    if (locked || sessionId) return;

    setChecking(true);
    setDiscountError("");
    setDiscount(null);

    try {
      setDiscount(await previewDbDiscount(id, code));
    } catch (e) {
      setDiscountError(e.message);
    } finally {
      setChecking(false);
    }
  }

  async function pay() {
    if (
      locked ||
      sessionId ||
      !reservation ||
      reservation.statusId !== 5
    ) {
      return;
    }

    setBusy(true);
    setError("");

    try {
      const result = await createStripeCheckout(
        id,
        discount?.code ?? null,
        discount?.finalTotal ?? reservation.totalPrice
      );

      if (!result.url) {
        throw new Error(
          "Negautas Stripe mokėjimo adresas."
        );
      }

      sessionStorage.setItem(storageKey, "true");

      window.location.assign(result.url);

    } catch (e) {
      if (e.message.includes("Stripe mokėjimas jau atliktas")) {
        try {
          const result = await confirmOnce(id, null);

          sessionStorage.removeItem(storageKey);

          navigate("/reservations", {
            replace: true,
            state: {
              paymentSuccess: true,
              paymentAmount: result.amount,
            },
          });
        } catch (confirmError) {
          setError(confirmError.message);
          setConfirmationFailed(true);
        }
      } else {
        setError(e.message);
      }

      setBusy(false);
    }
  }

  async function recoverPayment() {
    if (locked) return;

    setConfirming(true);
    setError("");

    try {
      const result = await confirmOnce(id, sessionId);

      sessionStorage.removeItem(storageKey);

      navigate("/reservations", {
        replace: true,
        state: {
          paymentSuccess: true,
          paymentAmount: result.amount,
        },
      });

    } catch (e) {
      setError(e.message);
      setConfirmationFailed(true);
    } finally {
      setConfirming(false);
    }
  }

  const services = reservation?.services ?? [];

  const extras = services.reduce(
    (sum, s) => sum + Number(s.totalPrice),
    0
  );

  const money = (n) => `${Number(n).toFixed(2)} €`;

  if (confirming) {
    return (
      <main className="page-container payment-page">
        <div
          className="payment-card"
          style={{ textAlign: "center" }}
        >
          <h1>Tvirtinamas mokėjimas...</h1>

          <p>
            Tikriname jūsų mokėjimą Stripe sistemoje.
          </p>

          <p>
            Patvirtinus mokėjimą būsite automatiškai
            nukreipti į savo rezervacijas.
          </p>
        </div>
      </main>
    );
  }

  return (
    <main className="page-container payment-page">
      <div className="payment-card">

        <h1>Mokėjimas</h1>

        {error && (
          <p className="error-message" role="alert">
            {error}
          </p>
        )}

        {cancelled === "true" && (
          <p className="payment-warning">
            Mokėjimas nutrauktas.
            Galite bandyti dar kartą.
          </p>
        )}

        {!id && <p>Rezervacija nepasirinkta.</p>}

        {id && !reservation && !error && (
          <p>Kraunama rezervacija...</p>
        )}

        {reservation && (
          <>
            <h2>{reservation.carName}</h2>

            <div className="payment-row">
              <span>Rezervacijos numeris</span>
              <strong>{reservation.number}</strong>
            </div>

            <div className="payment-row">
              <span>Nuomos laikotarpis</span>
              <strong>
                {reservation.startDate} – {reservation.endDate}
              </strong>
            </div>

            <div className="payment-row">
              <span>Paėmimas</span>
              <strong>{reservation.pickupLocation}</strong>
            </div>

            <div className="payment-row">
              <span>Grąžinimas</span>
              <strong>{reservation.returnLocation}</strong>
            </div>

            <div className="payment-row">
              <span>Būsena</span>
              <strong>{reservation.status}</strong>
            </div>

            <h3>Nuomos kainos suvestinė</h3>

            <div className="payment-row">
              <span>Automobilio nuoma (su tarifais)</span>
              <strong>
                {money(reservation.totalPrice - extras)}
              </strong>
            </div>

            {services.map((s) => (
              <div
                className="payment-row"
                key={s.serviceId}
              >
                <span>
                  {s.name} × {s.quantity}
                </span>
                <strong>{money(s.totalPrice)}</strong>
              </div>
            ))}

            <div className="payment-row">
              <span>Papildomos paslaugos iš viso</span>
              <strong>{money(extras)}</strong>
            </div>

            {reservation.statusId === 5 && !sessionId && (
              <form
                className="payment-discount"
                onSubmit={applyDiscount}
              >
                <label htmlFor="discount-code">
                  Nuolaidos kodas
                </label>

                <div className="payment-discount-input">
                  <input
                    id="discount-code"
                    value={code}
                    maxLength={255}
                    placeholder="Įveskite kodą"
                    disabled={locked}
                    onChange={(e) => {
                      setCode(e.target.value);
                      setDiscount(null);
                      setDiscountError("");
                    }}
                  />

                  <button
                    type="submit"
                    disabled={
                      locked || !code.trim()
                    }
                  >
                    {checking
                      ? "Tikrinama..."
                      : "Taikyti"}
                  </button>
                </div>

                {discountError && (
                  <p
                    className="error-message"
                    role="alert"
                  >
                    {discountError}
                  </p>
                )}

                {discount && (
                  <div
                    className="payment-discount-success"
                    role="status"
                  >
                    Kodas {discount.code} pritaikytas
                    ({discount.percentage} %).

                    <button
                      type="button"
                      disabled={locked}
                      onClick={() => {
                        setDiscount(null);
                        setCode("");
                        setDiscountError("");
                      }}
                    >
                      Pašalinti
                    </button>
                  </div>
                )}
              </form>
            )}

            {discount && (
              <div className="payment-row payment-discount-row">
                <span>
                  Nuolaida ({discount.percentage} %)
                </span>

                <strong>
                  −{money(discount.discountAmount)}
                </strong>
              </div>
            )}

            <div className="payment-total">
              <span>
                {sessionId
                  ? "Pradinė rezervacijos kaina"
                  : "Galutinė kaina"}
              </span>

              <strong>
                {money(
                  discount?.finalTotal ??
                    reservation.totalPrice
                )}
              </strong>
            </div>

            {reservation.statusId === 5 && (
              <>
                <p className="payment-notice">
                  Mokėjimas vykdomas per Stripe Sandbox.
                  Tikri pinigai nenuskaičiuojami.
                </p>

                {!sessionId && (
                  <button
                    className="primary-button payment-button"
                    disabled={locked}
                    onClick={pay}
                  >
                    {busy
                      ? "Atidaromas Stripe..."
                      : "Apmokėti su Stripe"}
                  </button>
                )}
              </>
            )}

            {reservation.statusId === 1 && (
              <div className="payment-success">
                Rezervacija sėkmingai apmokėta.
              </div>
            )}

            {reservation.statusId !== 1 &&
              reservation.statusId !== 5 && (
                <p className="payment-warning">
                  Šios rezervacijos apmokėti negalima.
                </p>
              )}
          </>
        )}

        {confirmationFailed && (
          <button
            type="button"
            className="payment-recover-button"
            disabled={locked}
            onClick={recoverPayment}
          >
            Pakartoti mokėjimo patvirtinimą
          </button>
        )}

        <Link
          className="payment-back-link"
          to="/reservations"
        >
          Mano rezervacijos
        </Link>

      </div>
    </main>
  );
}