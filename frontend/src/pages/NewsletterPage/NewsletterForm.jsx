import { useEffect, useState } from "react";
import { Link, useParams } from "react-router-dom";
import {
  createNewsletter,
  getNewsletter,
  updateNewsletter,
} from "../../services/newsletterService";
import "./Newsletter.css";

// Naujienlaiškio kūrimo langas – panaudojimo atvejis "Sukurti naujienlaiškį".
// Tas pats langas naudojamas ir esamam naujienlaiškiui redaguoti (tik admin).

const emptyForm = { topic: "", title: "", text: "" };
const MAX_HEADER_LENGTH = 255;
const MAX_TEXT_LENGTH = 5000;

function NewsletterForm() {
  const { id } = useParams();
  const isEdit = Boolean(id);

  const [form, setForm] = useState(emptyForm);
  const [saved, setSaved] = useState(null);
  const [message, setMessage] = useState("");
  const [error, setError] = useState("");
  const [errors, setErrors] = useState([]);
  const [saving, setSaving] = useState(false);
  const [loading, setLoading] = useState(isEdit);

  useEffect(() => {
    if (!isEdit) return;

    let active = true;

    getNewsletter(id)
      .then((newsletter) => {
        if (!active) return;
        setForm({
          topic: newsletter.topic,
          title: newsletter.title,
          text: newsletter.text,
        });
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
  }, [id, isEdit]);

  function handleChange(event) {
    setForm({ ...form, [event.target.name]: event.target.value });
  }

  // 3–8: Įvesti naujienlaiškio duomenis
  async function handleSubmit(event) {
    event.preventDefault();
    setMessage("");
    setError("");
    setErrors([]);
    setSaving(true);

    try {
      const result = isEdit
        ? await updateNewsletter(id, form)
        : await createNewsletter(form);

      setSaved(result.newsletter);
      setMessage(result.message);

      if (!isEdit) setForm(emptyForm);
    } catch (requestError) {
      setError(requestError.message);
      setErrors(requestError.errors ?? []);
    } finally {
      setSaving(false);
    }
  }

  return (
    <main className="page-container newsletter-page">
      <div className="page-heading">
        <div>
          <p className="home-subtitle">NAUJIENLAIŠKIAI</p>
          <h1>{isEdit ? "Naujienlaiškio redagavimas" : "Naujas naujienlaiškis"}</h1>
          <p className="page-description">
            {isEdit
              ? "Pakeiskite naujienlaiškio temą, pavadinimą arba tekstą."
              : "Sukurkite naujienlaiškį RiedaLT naudotojams."}
          </p>
        </div>
        <Link to="/newsletters" className="secondary-button">
          ← Visi naujienlaiškiai
        </Link>
      </div>

      <section className="management-layout">
        <form className="management-card" onSubmit={handleSubmit} noValidate>
          <h2>{isEdit ? "Redaguoti naujienlaiškį" : "Naujienlaiškio kūrimas"}</h2>

          {loading ? (
            <div className="management-empty">Kraunamas naujienlaiškis...</div>
          ) : (
            <>
              <label>
                Tema
                <input
                  name="topic"
                  value={form.topic}
                  onChange={handleChange}
                  maxLength={MAX_HEADER_LENGTH}
                  placeholder="Pvz., Vasaros pasiūlymai"
                />
              </label>

              <label>
                Pavadinimas
                <input
                  name="title"
                  value={form.title}
                  onChange={handleChange}
                  maxLength={MAX_HEADER_LENGTH}
                  placeholder="Pvz., -20 % savaitgalio nuomai"
                />
              </label>

              <label>
                Tekstas
                <textarea
                  name="text"
                  rows={12}
                  value={form.text}
                  onChange={handleChange}
                  maxLength={MAX_TEXT_LENGTH}
                />
                <span className="newsletter-counter">
                  {form.text.length} / {MAX_TEXT_LENGTH}
                </span>
              </label>

              {error && (
                <div className="feedback-error" role="alert">
                  {errors.length > 0 ? (
                    <>
                      <strong>Neteisingi naujienlaiškio duomenys.</strong>
                      <ul>
                        {errors.map((item) => (
                          <li key={item}>{item}</li>
                        ))}
                      </ul>
                    </>
                  ) : (
                    error
                  )}
                </div>
              )}

              <button type="submit" className="primary-button" disabled={saving}>
                {saving
                  ? "Saugoma..."
                  : isEdit
                    ? "Išsaugoti pakeitimus"
                    : "Sukurti naujienlaiškį"}
              </button>
            </>
          )}
        </form>

        <section className="management-card">
          {message && <p className="feedback-success" role="status">{message}</p>}

          {saved ? (
            <article className="newsletter-preview">
              <p className="home-subtitle">{saved.topic}</p>
              <h2>{saved.title}</h2>
              <p className="newsletter-text">{saved.text}</p>
              <p className="newsletter-meta">
                Nr. {saved.id} · {saved.date} · {saved.author}
              </p>
            </article>
          ) : (
            <div className="management-empty">
              {isEdit
                ? "Atnaujintas naujienlaiškis bus parodytas čia."
                : "Sukurtas naujienlaiškis bus parodytas čia."}
            </div>
          )}
        </section>
      </section>
    </main>
  );
}

export default NewsletterForm;
