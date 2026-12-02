import { applyPriceDiscount } from "../services/pricingService";
import "./PriceSummary.css";

function PriceSummary({ price, discountAmount = 0 }) {
  if (!price) return null;

  const totalPrice = applyPriceDiscount(price.totalPrice, discountAmount);

  const discountValue = price.totalPrice - totalPrice;

  return (
    <section className="price-summary">
      <div className="price-summary-heading">
        <span>KAINOS DETALIZACIJA</span>
        <h2>Nuomos kainos suvestinė</h2>
      </div>

      <div className="price-summary-row">
        <span>Nuomos laikotarpis</span>
        <strong>{price.rentalDays} par.</strong>
      </div>

      <div className="price-summary-row">
        <span>Bazinė paros kaina</span>
        <strong>{price.baseDailyPrice.toFixed(2)} €</strong>
      </div>

      <div className="price-summary-row">
        <span>Bazinė nuomos kaina</span>
        <strong>{price.basePrice.toFixed(2)} €</strong>
      </div>

      <div className="price-summary-row">
        <span>Sezoninių ir šventinių tarifų priemoka</span>

        <strong>+{price.tariffAdjustment.toFixed(2)} €</strong>
      </div>

      <div className="price-summary-row price-summary-subtotal">
        <span>Automobilio nuoma</span>
        <strong>{price.rentalPrice.toFixed(2)} €</strong>
      </div>

      {price.services.length > 0 && (
        <div className="price-summary-services">
          <h3>Papildomos paslaugos</h3>

          {price.services.map((service) => (
            <div className="price-summary-row" key={service.serviceId}>
              <div>
                <span>{service.name}</span>

                <small>
                  {service.quantity} vnt. × {service.unitPrice.toFixed(2)} € ×{" "}
                  {price.rentalDays} par.
                </small>
              </div>

              <strong>{service.totalPrice.toFixed(2)} €</strong>
            </div>
          ))}
        </div>
      )}

      <div className="price-summary-row price-summary-subtotal">
        <span>Papildomų paslaugų kaina</span>
        <strong>{price.servicesPrice.toFixed(2)} €</strong>
      </div>

      {discountAmount > 0 && (
        <>
          <div className="price-summary-row">
            <span>Kaina prieš nuolaidą</span>
            <strong>{price.totalPrice.toFixed(2)} €</strong>
          </div>

          <div className="price-summary-row price-summary-discount">
            <span>Nuolaida ({discountAmount}%)</span>
            <strong>−{discountValue.toFixed(2)} €</strong>
          </div>
        </>
      )}

      <details className="price-summary-details">
        <summary>Peržiūrėti kiekvienos paros kainą</summary>

        <div className="price-summary-days">
          {price.dailyPrices.map((day) => (
            <div key={day.date} className="price-summary-row">
              <div>
                <span>{day.date}</span>

                <small>Tarifo koeficientas ×{day.coefficient}</small>
              </div>

              <strong>{day.price.toFixed(2)} €</strong>
            </div>
          ))}
        </div>
      </details>

      <div className="price-summary-total">
        <div>
          <span>Galutinė nuomos kaina</span>
          <small>Už visą nuomos laikotarpį</small>
        </div>

        <strong>{totalPrice.toFixed(2)} €</strong>
      </div>
    </section>
  );
}

export default PriceSummary;
