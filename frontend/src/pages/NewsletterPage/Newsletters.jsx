import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import {
  deleteNewsletter,
  getNewsletters,
} from "../../services/newsletterService";
import "./Newsletter.css";

// Naujienlaiškių sąrašas – matomas visiems naudotojams.
// Kurti, redaguoti ir šalinti naujienlaiškius gali tik administratorius.

function Newsletters({ user }) {
  const isAdmin = user?.role === "admin";

  const [newsletters, setNewsletters] = useState([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState("");
  const [message, setMessage] = useState("");
  const [deletingId, setDeletingId] = useState(null);

  useEffect(() => {
    let active = true;

    getNewsletters()
      .then((data) => {
        if (active) setNewsletters(data);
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

  async function handleDelete(newsletter) {
    if (
      !window.confirm(
        `Ar tikrai norite pašalinti naujienlaiškį „${newsletter.title}“?`,
      )
    ) {
      return;
    }

    setMessage("");
    setError("");
    setDeletingId(newsletter.id);

    try {
      const result = await deleteNewsletter(newsletter.id);
      setNewsletters((current) =>
        current.filter((item) => item.id !== newsletter.id),
      );
      setMessage(result.message);
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setDeletingId(null);
    }
  }

  return (
    <main className="page-container newsletter-page">
      <div className="page-heading">
        <div>
          <p className="home-subtitle">NAUJIENOS</p>
          <h1>Naujienlaiškiai</h1>
          <p className="page-description">
            RiedaLT naujienos, pasiūlymai ir pranešimai.
          </p>
        </div>
        {isAdmin && (
          <Link to="/newsletters/new" className="primary-button">
            Sukurti naujienlaiškį
          </Link>
        )}
      </div>

      {message && <p className="feedback-success" role="status">{message}</p>}
      {error && <p className="feedback-error" role="alert">{error}</p>}

      {loading ? (
        <div className="management-empty">Kraunami naujienlaiškiai...</div>
      ) : newsletters.length === 0 ? (
        !error && (
          <div className="management-empty">Naujienlaiškių dar nėra.</div>
        )
      ) : (
        <section className="newsletter-list">
          {newsletters.map((newsletter) => (
            <article
              key={newsletter.id}
              className="management-card newsletter-preview"
            >
              <div className="newsletter-card-heading">
                <p className="home-subtitle">{newsletter.topic}</p>
                {isAdmin && (
                  <div className="newsletter-actions">
                    <Link
                      to={`/newsletters/${newsletter.id}/edit`}
                      className="secondary-button newsletter-edit-link"
                    >
                      Redaguoti
                    </Link>
                    <button
                      type="button"
                      className="danger-button newsletter-delete-button"
                      onClick={() => handleDelete(newsletter)}
                      disabled={deletingId !== null}
                    >
                      {deletingId === newsletter.id ? "Šalinama..." : "Pašalinti"}
                    </button>
                  </div>
                )}
              </div>
              <h2>{newsletter.title}</h2>
              <p className="newsletter-text">{newsletter.text}</p>
              <p className="newsletter-meta">
                {newsletter.date} · {newsletter.author}
              </p>
            </article>
          ))}
        </section>
      )}
    </main>
  );
}

export default Newsletters;
