import "./AdditionalServices.css";

function AdditionalServices({
  services,
  selectedServices,
  onChange,
  rentalDays = 0,
  disabled = false,
}) {
  const dailyTotal = services.reduce(
    (total, service) =>
      total + service.price * (selectedServices[service.id] || 0),
    0,
  );

  const selectedCount = Object.values(selectedServices).reduce(
    (total, quantity) => total + quantity,
    0,
  );

  return (
    <section className="additional-services">
      <div className="additional-services-heading">
        <div>
          <span className="additional-services-eyebrow">
            INDIVIDUALI KELIONĖ
          </span>

          <h2>Papildomos paslaugos</h2>

          <p>
            Pasirinkite kelionei reikalingas paslaugas. Visos nurodytos kainos
            taikomos vienai nuomos parai.
          </p>
        </div>

        <span className="additional-services-optional">Neprivaloma</span>
      </div>

      <div className="additional-services-list">
        {services.map((service) => {
          const quantity = selectedServices[service.id] || 0;
          const selected = quantity > 0;

          return (
            <article
              key={service.id}
              className={`additional-service-card ${
                selected ? "is-selected" : ""
              }`}
            >
              <div className="additional-service-content">
                <div className="additional-service-title">
                  <h3>{service.name}</h3>

                  {selected && (
                    <span className="additional-service-badge">Pasirinkta</span>
                  )}
                </div>

                <p>{service.description}</p>

                <div className="additional-service-price">
                  <strong>{service.price.toFixed(2)} €</strong>

                  <span>/ para</span>
                </div>

                {selected && rentalDays > 0 && (
                  <span className="additional-service-subtotal">
                    Už {rentalDays} par. –{" "}
                    {(service.price * quantity * rentalDays).toFixed(2)} €
                  </span>
                )}
              </div>

              <div className="additional-service-control">
                {service.maxQuantity === 1 ? (
                  <label className="additional-service-checkbox">
                    <input
                      type="checkbox"
                      checked={selected}
                      disabled={disabled}
                      onChange={(event) =>
                        onChange(service.id, event.target.checked ? 1 : 0)
                      }
                    />

                    <span>{selected ? "Pridėta" : "Pridėti"}</span>
                  </label>
                ) : (
                  <div className="additional-service-quantity">
                    <span className="additional-quantity-label">Kiekis</span>

                    <div className="additional-quantity-stepper">
                      <button
                        type="button"
                        aria-label={`Sumažinti: ${service.name}`}
                        disabled={disabled || quantity === 0}
                        onClick={() => onChange(service.id, quantity - 1)}
                      >
                        −
                      </button>

                      <span aria-live="polite">{quantity}</span>

                      <button
                        type="button"
                        aria-label={`Padidinti: ${service.name}`}
                        disabled={disabled || quantity >= service.maxQuantity}
                        onClick={() => onChange(service.id, quantity + 1)}
                      >
                        +
                      </button>
                    </div>

                    <small>Daugiausia {service.maxQuantity} vnt.</small>
                  </div>
                )}
              </div>
            </article>
          );
        })}
      </div>

      <div className="additional-services-footer">
        <div>
          <span>Pasirinkta paslaugų vienetų</span>
          <strong>{selectedCount}</strong>
        </div>

        <div>
          <span>Papildomai už parą</span>
          <strong>{dailyTotal.toFixed(2)} €</strong>
        </div>

        {rentalDays > 0 && (
          <div className="additional-services-total">
            <span>Už visą nuomos laikotarpį</span>

            <strong>{(dailyTotal * rentalDays).toFixed(2)} €</strong>
          </div>
        )}
      </div>
    </section>
  );
}

export default AdditionalServices;
