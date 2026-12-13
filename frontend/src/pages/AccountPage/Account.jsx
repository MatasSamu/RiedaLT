import { useEffect, useState } from "react";
import {
  deleteAccount,
  getAccount,
  updateAccount,
} from "../../services/accountService";
import { getAdminUsers, setCurrentUser } from "../../services/authService";
import "./Account.css";

// Paskyros valdymo langas
// Panaudojimo atvejai: "Redaguoti paskyrą" (visi prisijungę IS naudotojai,
// administratorius – bet kurią paskyrą) ir "Šalinti paskyrą" (administratorius, tik kitų naudotojų paskyras).

const emptyForm = {
  firstName: "",
  lastName: "",
  email: "",
  phone: "",
  birthDate: "",
  newPassword: "",
};

function getRoleName(role) {
  if (role === "admin") return "Administratorius";
  if (role === "employee") return "Darbuotojas";
  return "Klientas";
}

function toKey(userType, id) {
  return `${userType}:${id}`;
}

function fromKey(key) {
  const [userType, id] = key.split(":");
  return { userType, id: Number(id) };
}

function Account({ user, onAuthChange }) {
  const isAdmin = user.role === "admin";
  const ownKey = toKey(user.role === "customer" ? "customer" : "employee", user.id);

  const [selectedKey, setSelectedKey] = useState(ownKey);
  const [accounts, setAccounts] = useState([]);
  const [account, setAccount] = useState(null);
  // overview – paskyros valdymo langas, edit – redagavimo forma,
  // confirmDelete – paskyros šalinimo užklausa
  const [view, setView] = useState("overview");
  const [form, setForm] = useState(emptyForm);
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [message, setMessage] = useState("");
  const [error, setError] = useState("");
  const [errors, setErrors] = useState([]);

  useEffect(() => {
    if (!isAdmin) return;

    let active = true;
    getAdminUsers()
      .then((data) => {
        if (active) setAccounts(data);
      })
      .catch((requestError) => {
        if (active) setError(requestError.message);
      });

    return () => {
      active = false;
    };
  }, [isAdmin]);

  // Atidaryti paskyros valdymo langą / Pateikti paskyros valdymo langą
  useEffect(() => {
    let active = true;
    const { userType, id } = fromKey(selectedKey);

    getAccount(userType, id)
      .then((data) => {
        if (active) setAccount(data);
      })
      .catch((requestError) => {
        if (active) {
          setAccount(null);
          setError(requestError.message);
        }
      })
      .finally(() => {
        if (active) setLoading(false);
      });

    return () => {
      active = false;
    };
  }, [selectedKey]);

  function clearFeedback() {
    setMessage("");
    setError("");
    setErrors([]);
  }

  // Redaguoti paskyrą 1–4: atidaryti redagavimo formą su esamais duomenimis
  async function openEditForm() {
    clearFeedback();
    setLoading(true);

    try {
      const { userType, id } = fromKey(selectedKey);
      const data = await getAccount(userType, id);

      setAccount(data);
      setForm({
        firstName: data.firstName,
        lastName: data.lastName,
        email: data.email,
        phone: data.phone,
        birthDate: data.birthDate ?? "",
        newPassword: "",
      });
      setView("edit");
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  function handleChange(event) {
    setForm({ ...form, [event.target.name]: event.target.value });
  }

  // Redaguoti paskyrą 5–10
  async function handleSubmit(event) {
    event.preventDefault();
    clearFeedback();
    setSaving(true);

    try {
      const result = await updateAccount(account.userType, account.id, form);
      const updated = result.account;

      setAccount(updated);
      setMessage(result.message);
      setView("overview");

      if (updated.isCurrentUser) {
        const sessionUser = {
          ...user,
          firstName: updated.firstName,
          lastName: updated.lastName,
          email: updated.email,
        };
        setCurrentUser(sessionUser);
        onAuthChange(sessionUser);
      }

      setAccounts((current) =>
        current.map((item) =>
          item.userType === updated.userType && item.id === updated.id
            ? {
                ...item,
                firstName: updated.firstName,
                lastName: updated.lastName,
                email: updated.email,
              }
            : item,
        ),
      );
    } catch (requestError) {
      setError(requestError.message);
      setErrors(requestError.errors ?? []);
    } finally {
      setSaving(false);
    }
  }

  // Šalinti paskyrą 3–4: pasirinkti šalinimą, pateikti šalinimo užklausą
  function chooseDeletion() {
    clearFeedback();
    setView("confirmDelete");
  }

  // Šalinti paskyrą 10–11: atšaukti šalinimą, grįžti į valdymo langą
  function cancelDeletion() {
    clearFeedback();
    setView("overview");
  }

  // Šalinti paskyrą 5–9 (tik kitų naudotojų paskyros)
  async function confirmDeletion() {
    clearFeedback();
    setSaving(true);

    try {
      await deleteAccount(account.userType, account.id);
      const deletedName = `${account.firstName} ${account.lastName}`.trim();
      const deletedKey = toKey(account.userType, account.id);

      setAccounts((current) =>
        current.filter((item) => toKey(item.userType, item.id) !== deletedKey),
      );
      setMessage(
        `Paskyra „${deletedName}“ (${account.email}) sėkmingai pašalinta, jos prisijungimo sesija užbaigta.`,
      );
      setAccount(null);
      setView("overview");
      setLoading(true);
      setSelectedKey(ownKey);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setSaving(false);
    }
  }

  const isCustomerAccount = account?.userType === "customer";

  return (
    <main className="page-container account-page">
      <div className="page-heading">
        <div>
          <p className="home-subtitle">PASKYRA</p>
          <h1>Paskyros valdymas</h1>
          <p className="page-description">
            {isAdmin
              ? "Peržiūrėkite ir redaguokite bet kurią paskyrą, šalinkite kitų naudotojų paskyras."
              : "Peržiūrėkite ir redaguokite savo paskyros duomenis."}
          </p>
        </div>
        <span className="role-badge">{getRoleName(user.role)}</span>
      </div>

      {isAdmin && (
        <section className="management-card account-selector">
          <label>
            Valdoma paskyra
            <select
              value={selectedKey}
              onChange={(event) => {
                clearFeedback();
                setLoading(true);
                setView("overview");
                setSelectedKey(event.target.value);
              }}
              disabled={view !== "overview" || saving}
            >
              <option value={ownKey}>Mano paskyra</option>
              {accounts
                .filter((item) => toKey(item.userType, item.id) !== ownKey)
                .map((item) => (
                  <option
                    key={toKey(item.userType, item.id)}
                    value={toKey(item.userType, item.id)}
                  >
                    {item.firstName} {item.lastName} – {item.email} (
                    {getRoleName(item.role)})
                  </option>
                ))}
            </select>
          </label>
        </section>
      )}

      <section className="management-card account-card">
        {message && <p className="feedback-success" role="status">{message}</p>}

        {error && (
          <div className="feedback-error" role="alert">
            {errors.length > 1 ? (
              <ul>
                {errors.map((item) => (
                  <li key={item}>{item}</li>
                ))}
              </ul>
            ) : (
              error
            )}
          </div>
        )}

        {loading && !account && (
          <div className="management-empty">Kraunami paskyros duomenys...</div>
        )}

        {account && view === "overview" && (
          <>
            <div className="section-heading">
              <h2>
                {account.firstName} {account.lastName}
                {account.isCurrentUser && (
                  <span className="account-self"> (jūsų paskyra)</span>
                )}
              </h2>
              <span>{getRoleName(account.role)}</span>
            </div>

            <dl className="account-details">
              <dt>El. paštas</dt>
              <dd>{account.email}</dd>
              <dt>Telefonas</dt>
              <dd>{account.phone}</dd>
              {isCustomerAccount && (
                <>
                  <dt>Gimimo data</dt>
                  <dd>{account.birthDate}</dd>
                </>
              )}
            </dl>

            <div className="form-actions">
              <button
                type="button"
                className="primary-button"
                onClick={openEditForm}
                disabled={loading}
              >
                Redaguoti paskyrą
              </button>

              {isAdmin && !account.isCurrentUser && (
                <button
                  type="button"
                  className="danger-button account-delete-button"
                  onClick={chooseDeletion}
                >
                  Šalinti paskyrą
                </button>
              )}
            </div>
          </>
        )}

        {account && view === "edit" && (
          <form onSubmit={handleSubmit} noValidate>
            <h2>Paskyros redagavimas</h2>
            <p className="form-hint">
              Pakeiskite norimus duomenis. Slaptažodžio lauką palikite tuščią,
              jei jo keisti nenorite.
            </p>

            <div className="form-row">
              <label>
                Vardas
                <input
                  name="firstName"
                  value={form.firstName}
                  onChange={handleChange}
                  maxLength={255}
                  autoComplete="given-name"
                />
              </label>
              <label>
                Pavardė
                <input
                  name="lastName"
                  value={form.lastName}
                  onChange={handleChange}
                  maxLength={255}
                  autoComplete="family-name"
                />
              </label>
            </div>

            <label>
              El. paštas
              <input
                name="email"
                type="email"
                value={form.email}
                onChange={handleChange}
                maxLength={255}
                autoComplete="email"
              />
            </label>

            <div className="form-row">
              <label>
                Telefonas
                <input
                  name="phone"
                  type="tel"
                  value={form.phone}
                  onChange={handleChange}
                  maxLength={20}
                  autoComplete="tel"
                />
              </label>

              {isCustomerAccount && (
                <label>
                  Gimimo data
                  <input
                    name="birthDate"
                    type="date"
                    value={form.birthDate}
                    onChange={handleChange}
                  />
                </label>
              )}
            </div>

            <label>
              Naujas slaptažodis (neprivaloma)
              <input
                name="newPassword"
                type="password"
                value={form.newPassword}
                onChange={handleChange}
                autoComplete="new-password"
              />
            </label>

            <div className="form-actions">
              <button type="submit" className="primary-button" disabled={saving}>
                {saving ? "Saugoma..." : "Išsaugoti pakeitimus"}
              </button>
              <button
                type="button"
                className="secondary-button"
                onClick={() => {
                  clearFeedback();
                  setView("overview");
                }}
                disabled={saving}
              >
                Atšaukti
              </button>
            </div>
          </form>
        )}

        {account && view === "confirmDelete" && (
          <div className="account-delete-confirm">
            <h2>Ar tikrai norite pašalinti paskyrą?</h2>
            <p>
              Bus pašalinta paskyra <strong>{account.firstName} {account.lastName}</strong>{" "}
              ({account.email}). Naudotojas nebegalės prisijungti, o jo
              prisijungimo sesija bus užbaigta.
            </p>
            <div className="form-actions">
              <button
                type="button"
                className="danger-button account-delete-button"
                onClick={confirmDeletion}
                disabled={saving}
              >
                {saving ? "Šalinama..." : "Patvirtinti pašalinimą"}
              </button>
              <button
                type="button"
                className="secondary-button"
                onClick={cancelDeletion}
                disabled={saving}
              >
                Atšaukti
              </button>
            </div>
          </div>
        )}
      </section>
    </main>
  );
}

export default Account;
