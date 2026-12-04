import { useState } from "react";
import { Link, useNavigate, useLocation } from "react-router-dom";
import { loginUser } from "../services/authService";

function LoginPage({ onAuthChange }) {
  const navigate = useNavigate();
  const location = useLocation();

  const redirectPath = location.state?.from
    ? `${location.state.from.pathname}${location.state.from.search || ""}`
    : "/";

  const [email, setEmail] = useState("");
  const [password, setPassword] = useState("");
  const [error, setError] = useState("");
  const [loading, setLoading] = useState(false);

  async function handleSubmit(event) {
    event.preventDefault();

    setError("");
    setLoading(true);

    try {
      const user = await loginUser(email, password);

      onAuthChange(user);

      navigate(redirectPath, { replace: true });
    } catch (err) {
      setError(err.message);
    } finally {
      setLoading(false);
    }
  }

  return (
    <main className="registration-page">
      <section className="registration-card">
        <p className="home-subtitle">SVEIKI SUGRĮŽĘ Į RIEDALT</p>

        <h1>Prisijungti</h1>

        {location.state?.registrationMessage && (
          <p className="registration-intro" role="status">
            {location.state.registrationMessage}
          </p>
        )}

        <p className="registration-intro">
          Įveskite savo paskyros prisijungimo duomenis.
        </p>

        <form className="registration-form" onSubmit={handleSubmit}>
          <label>
            El. paštas
            <input
              type="email"
              autoComplete="email"
              value={email}
              onChange={(event) => setEmail(event.target.value)}
              required
            />
          </label>

          <label>
            Slaptažodis
            <input
              type="password"
              autoComplete="current-password"
              value={password}
              onChange={(event) => setPassword(event.target.value)}
              required
            />
          </label>

          {error && (
            <p className="error-message" role="alert">
              {error}
            </p>
          )}

          <button type="submit" className="primary-button" disabled={loading}>
            {loading ? "Jungiamasi..." : "Prisijungti"}
          </button>
        </form>

        <p className="registration-intro">
          Neturite paskyros? <Link to="/register">Registruotis</Link>
        </p>
      </section>
    </main>
  );
}

export default LoginPage;
