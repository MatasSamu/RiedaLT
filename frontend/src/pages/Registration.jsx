import { useState } from "react";
import { Link, useNavigate } from "react-router-dom";
import { registerUser } from "../services/authService";

const emptyForm = {
  firstName: "",
  lastName: "",
  email: "",
  phone: "",
  birthDate: "",
  password: "",
  confirmPassword: "",
};

function Registration() {
  const navigate = useNavigate();
  const [form, setForm] = useState(emptyForm);
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  function handleChange(event) {
    setForm({ ...form, [event.target.name]: event.target.value });
    setError("");
  }

  async function handleSubmit(event) {
    event.preventDefault();

    if (form.password.length < 8) {
      setError("Slaptažodį turi sudaryti bent 8 simboliai.");
      return;
    }

    if (form.password !== form.confirmPassword) {
      setError("Slaptažodžiai nesutampa.");
      return;
    }

    setError("");
    setLoading(true);
    try {
      await registerUser(form);
      navigate("/login", {
        replace: true,
        state: { registrationMessage: "Registracija sėkminga. Prisijunkite." },
      });
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoading(false);
    }
  }

  return (
    <main className="registration-page">
      <section className="registration-card">
        <p className="home-subtitle">SVEIKI ATVYKĘ Į RIEDALT</p>
        <h1>Sukurkite paskyrą</h1>

        <p className="registration-intro">
          Užpildykite duomenis, kad sukurtumėte nuomos sistemos paskyrą.
        </p>
        <form className="registration-form" onSubmit={handleSubmit}>
          <div className="form-row">
            <label>
              Vardas
              <input
                name="firstName"
                autoComplete="given-name"
                maxLength={255}
                value={form.firstName}
                onChange={handleChange}
                required
              />
            </label>
            <label>
              Pavardė
              <input
                name="lastName"
                autoComplete="family-name"
                maxLength={255}
                value={form.lastName}
                onChange={handleChange}
                required
              />
            </label>
          </div>
          <label>
            El. paštas
            <input
              name="email"
              type="email"
              autoComplete="email"
              maxLength={255}
              value={form.email}
              onChange={handleChange}
              required
            />
          </label>
          <label>
            Telefono numeris
            <input
              name="phone"
              type="tel"
              autoComplete="tel"
              maxLength={20}
              value={form.phone}
              onChange={handleChange}
              required
            />
          </label>
          <label>
            Gimimo data
            <input
              name="birthDate"
              type="date"
              autoComplete="bday"
              max={new Date().toLocaleDateString("sv-SE")}
              value={form.birthDate}
              onChange={handleChange}
              required
            />
          </label>
          <label>
            Slaptažodis
            <input
              name="password"
              type="password"
              autoComplete="new-password"
              minLength={8}
              maxLength={128}
              value={form.password}
              onChange={handleChange}
              required
            />
          </label>
          <label>
            Pakartokite slaptažodį
            <input
              name="confirmPassword"
              type="password"
              autoComplete="new-password"
              minLength={8}
              maxLength={128}
              value={form.confirmPassword}
              onChange={handleChange}
              required
            />
          </label>
          {error && (
            <p className="error-message" role="alert">
              {error}
            </p>
          )}
          <button type="submit" className="primary-button" disabled={loading}>
            {loading ? "Registruojama..." : "Registruotis"}
          </button>
        </form>
        <p className="registration-intro">
          Jau turite paskyrą? <Link to="/login">Prisijunkite</Link>
        </p>
      </section>
    </main>
  );
}

export default Registration;
