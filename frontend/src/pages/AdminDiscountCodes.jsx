import { useEffect, useState } from "react";
import {
  createAdminDiscountCode,
  deleteAdminDiscountCode,
  deactivateAdminDiscountCode,
  getAdminDiscountCodes,
} from "../services/discountService";

const emptyForm = {
  amount: 10,
  maxUses: 1,
  validFrom: "",
  validUntil: "",
};

function getDiscountStatus(discount) {
  if (!discount.active) return "Neaktyvus";

  const now = new Date();
  const today = [
    now.getFullYear(),
    String(now.getMonth() + 1).padStart(2, "0"),
    String(now.getDate()).padStart(2, "0"),
  ].join("-");

  if (discount.validFrom > today) return "Dar negalioja";
  if (discount.validUntil < today) return "Pasibaigęs";
  if (
    discount.maxUses !== null &&
    discount.maxUses !== undefined &&
    discount.uses >= discount.maxUses
  ) {
    return "Limitas pasiektas";
  }

  return "Aktyvus";
}

function AdminDiscountCodes() {
  const [codes, setCodes] = useState([]);
  const [form, setForm] = useState(emptyForm);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [unlimitedUses, setUnlimitedUses] = useState(false);

  async function reloadCodes() {
    setCodes(await getAdminDiscountCodes());
  }

  useEffect(() => {
    let active = true;

    getAdminDiscountCodes()
      .then((data) => {
        if (active) setCodes(data);
      })
      .catch((requestError) => {
        if (active) setError(requestError.message);
      })
      .finally(() => {
        if (active) setLoading(false);
      });

    return () => {
      active = false;
    };
  }, []);

  function handleChange(event) {
    setForm({ ...form, [event.target.name]: event.target.value });
  }

  async function handleSubmit(event) {
    event.preventDefault();

    const amount = Number(form.amount);
    const maxUses = unlimitedUses ? null : Number(form.maxUses);
    if (
      !form.validFrom ||
      !form.validUntil ||
      amount < 1 ||
      amount > 90 ||
      (!unlimitedUses &&
        (!Number.isInteger(maxUses) ||
          maxUses < 1 ||
          maxUses > 100000))
    ) {
      setError("Įveskite 1–90 % nuolaidą, galiojimo laikotarpį ir galiojantį panaudojimų skaičių.");
      return;
    }

    if (form.validUntil < form.validFrom) {
      setError("Galiojimo pabaiga negali būti ankstesnė už pradžią.");
      return;
    }

    setSaving(true);
    setError("");
    try {
      await createAdminDiscountCode({
        ...form,
        amount,
        maxUses,
      });
      await reloadCodes();
      setForm(emptyForm);
      setUnlimitedUses(false);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setSaving(false);
    }
  }

  async function removeCode(id) {
    const discount = codes.find((item) => item.id === id);
    if (!discount || !discount.active) return;

    const confirmed = window.confirm(
      `Ar tikrai norite išjungti kodą ${discount.code}?`,
    );

    if (!confirmed) {
      return;
    }

    setError("");
    try {
      await deactivateAdminDiscountCode(id);
      await reloadCodes();
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  async function deleteCode(id) {
    const discount = codes.find((item) => item.id === id);
    if (!discount || discount.uses > 0) return;

    const confirmed = window.confirm(
      `Ar tikrai visam laikui ištrinti dar nepanaudotą kodą ${discount.code}?`,
    );

    if (!confirmed) return;

    setError("");
    try {
      await deleteAdminDiscountCode(id);
      await reloadCodes();
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  return (
    <main className="page-container">
      <div className="page-heading">
        <div>
          <p className="home-subtitle">ADMINISTRAVIMO ZONA</p>
          <h1>Nuolaidos kodai</h1>
          <p className="page-description">
            Sugeneruokite kodą ir peržiūrėkite visus sukurtus kodus.
          </p>
        </div>
        <span className="role-badge">Administratorius</span>
      </div>

      <section className="management-layout">
        <form className="management-card" onSubmit={handleSubmit}>
          <h2>Generuoti nuolaidos kodą</h2>
          <p className="form-hint">
            Unikalų kodą saugiai sugeneruoja backend ir išsaugo duomenų bazėje.
          </p>
          <label>
            Nuolaida (%)
            <input
              name="amount"
              type="number"
              min="1"
              max="90"
              step="1"
              value={form.amount}
              onChange={handleChange}
            />
          </label>
          <label>
            Maksimalus panaudojimų skaičius
            <input
              name="maxUses"
              type="number"
              min="1"
              max="100000"
              step="1"
              value={form.maxUses}
              onChange={handleChange}
              disabled={unlimitedUses}
              required={!unlimitedUses}
            />
          </label>
          <label className="discount-unlimited-option">
            <input
              type="checkbox"
              checked={unlimitedUses}
              onChange={(event) => setUnlimitedUses(event.target.checked)}
            />
            Neribotas panaudojimų skaičius
          </label>
          <div className="form-row">
            <label>
              Galioja nuo
              <input
                name="validFrom"
                type="date"
                value={form.validFrom}
                onChange={handleChange}
              />
            </label>
            <label>
              Galioja iki
              <input
                name="validUntil"
                type="date"
                value={form.validUntil}
                onChange={handleChange}
              />
            </label>
          </div>
          {error && <p className="error-message">{error}</p>}
          <button type="submit" className="primary-button">
            {saving ? "Saugoma..." : "Sugeneruoti kodą"}
          </button>
        </form>

        <section className="management-card">
          <div className="section-heading">
            <h2>Visi nuolaidos kodai</h2>
            <span>{codes.length} vnt.</span>
          </div>
          {error && <p className="error-message" role="alert">{error}</p>}
          <div className="discount-list">
            {loading ? (
              <div className="management-empty">Kraunami nuolaidų kodai...</div>
            ) : codes.length === 0 ? (
              <div className="management-empty">Nuolaidų kodų dar nėra.</div>
            ) : codes.map((discount) => {
              const status = getDiscountStatus(discount);
              return (
                <article className="discount-item" key={discount.id}>
                <div>
                  <strong>{discount.code}</strong>
                  <p>
                    {discount.amount}% · {discount.type} ·{" "}
                    {discount.validFrom} – {discount.validUntil}
                  </p>
                  <p>
                    Panaudota: {discount.uses} /{" "}
                    {discount.maxUses ?? "neribotai"}
                  </p>
                </div>
                <div className="discount-actions">
                  <span
                    className={`code-status ${
                      status === "Aktyvus" ? "" : "code-status-inactive"
                    }`}
                  >
                    {status}
                  </span>
                  <button
                    type="button"
                    className="delete-code-button"
                    onClick={() => removeCode(discount.id)}
                    disabled={!discount.active}
                  >
                    Išjungti
                  </button>
                  <button
                    type="button"
                    className="delete-code-button"
                    onClick={() => deleteCode(discount.id)}
                    disabled={discount.uses > 0}
                    title={
                      discount.uses > 0
                        ? "Panaudoto kodo ištrinti negalima dėl mokėjimų istorijos."
                        : "Ištrinti nepanaudotą kodą visam laikui."
                    }
                  >
                    Ištrinti
                  </button>
                </div>
                </article>
              );
            })}
          </div>
        </section>
      </section>
    </main>
  );
}

export default AdminDiscountCodes;
