
import { useEffect, useState } from "react";
import { Link } from "react-router-dom";
import { getCurrentUser } from "../../services/authService";
import {
  getReviews,
  addReview,
  updateReview,
  deleteReview,
} from "../../services/reviewService";
import "./Reviews.css";

function Reviews() {
  const user = getCurrentUser();
  const [reviews, setReviews] = useState([]);

  const [rating, setRating] = useState(5);
  const [comment, setComment] = useState("");
  const [editingId, setEditingId] = useState(null);
  const [error, setError] = useState("");

  const [loading, setLoading] = useState(true);
  const [busy, setBusy] = useState(false);
  const [success, setSuccess] = useState("");
  useEffect(() => {
    let active = true;
    getReviews().then(data => { if (active) setReviews(data); })
      .catch(err => { if (active) setError(err.message); })
      .finally(() => { if (active) setLoading(false); });
    return () => { active = false; };
  }, []);

  const average = reviews.length
    ? (
        reviews.reduce((sum, review) => sum + Number(review.rating), 0) /
        reviews.length
      ).toFixed(1)
    : "0.0";

  async function refreshReviews() {
    setReviews(await getReviews());
  }

  function resetForm() {
    setRating(5);
    setComment("");
    setEditingId(null);
    setError("");
  }

  async function handleSubmit(e) {
    e.preventDefault();
    setError("");

    if (busy) return;
    setSuccess("");
    if (user?.role !== "customer") {
      setError("Norėdami palikti atsiliepimą, prisijunkite.");
      return;
    }


    if (!comment.trim()) {
      setError("Įrašykite atsiliepimą.");
      return;
    }

    setBusy(true);
    try {
      if (editingId) {
        await updateReview(editingId, {
          rating: Number(rating),
          comment: comment.trim(),
        });
      } else {
        await addReview({
          rating: Number(rating),
          comment: comment.trim(),
        });
      }

      const message = editingId ? "Atsiliepimas sėkmingai atnaujintas." : "Atsiliepimas paskelbtas.";
      await refreshReviews();
      resetForm();
      setSuccess(message);
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  }

  function handleEdit(review) {
    setEditingId(review.id);
    setRating(Number(review.rating));
    setComment(review.comment);
    setError("");

    document
      .getElementById("reviews-form")
      ?.scrollIntoView({ behavior: "smooth" });
  }

  async function handleDelete(review) {
    if (busy) return;
    if (!window.confirm("Ar tikrai norite ištrinti atsiliepimą?")) {
      return;
    }

    setBusy(true);
    setSuccess("");
    try {
      await deleteReview(review.id);
      await refreshReviews();
      setSuccess("Atsiliepimas ištrintas.");

      if (editingId === review.id) {
        resetForm();
      }
    } catch (err) {
      setError(err.message);
    } finally {
      setBusy(false);
    }
  }


  function renderStars(value) {
    return (
      <span className="reviews-stars" aria-label={`${value} iš 5 žvaigždučių`}>
        {"★".repeat(Number(value))}
        <span className="reviews-stars-empty">
          {"☆".repeat(5 - Number(value))}
        </span>
      </span>
    );
  }

  return (
    <main className="page-container reviews-page">
      <section className="page-heading">
        <p className="home-subtitle">KLIENTŲ PATIRTYS</p>
        <h1>Atsiliepimai</h1>
        <p className="page-description">
          Sužinokite, ką apie RiedaLT nuomos paslaugas mano mūsų klientai.
          Pasidalinkite ir savo patirtimi.
        </p>
      </section>

      <section className="reviews-summary">
        <div className="reviews-summary-score">
          <strong>{average}</strong>
          <div>
            {renderStars(Math.round(Number(average)))}
            <p>Vidutinis klientų įvertinimas</p>
          </div>
        </div>

        <div className="reviews-summary-count">
          <strong>{reviews.length}</strong>
          <span>
            {reviews.length === 1 ? "Atsiliepimas" : "Atsiliepimai"}
          </span>
        </div>
      </section>

      <section className="reviews-form-card" id="reviews-form">
        <div className="reviews-section-heading">
          <p className="home-subtitle">PASIDALINKITE PATIRTIMI</p>
          <h2>
            {editingId ? "Redaguoti atsiliepimą" : "Palikti atsiliepimą"}
          </h2>
        </div>

        {user?.role !== "customer" ? (
          <div className="reviews-login-message">
            <p>
              Norėdami parašyti atsiliepimą, pirmiausia prisijunkite
              prie savo paskyros.
            </p>
            <Link to="/login" className="primary-button">
              Prisijungti
            </Link>
          </div>
        ) : (
          <form className="reviews-form" onSubmit={handleSubmit}>
            <div className="reviews-form-row">


              <div className="reviews-field">
                <label htmlFor="review-rating">Įvertinimas</label>
                <select
                  id="review-rating"
                  value={rating}
                  onChange={(e) => setRating(Number(e.target.value))}
                >
                  <option value={5}>★★★★★ – Puikiai</option>
                  <option value={4}>★★★★☆ – Labai gerai</option>
                  <option value={3}>★★★☆☆ – Gerai</option>
                  <option value={2}>★★☆☆☆ – Vidutiniškai</option>
                  <option value={1}>★☆☆☆☆ – Prastai</option>
                </select>
              </div>
            </div>

            <div className="reviews-field">
              <label htmlFor="review-comment">Jūsų atsiliepimas</label>
              <textarea
                id="review-comment"
                rows={5}
                maxLength={255}
                placeholder="Papasakokite apie savo patirtį..."
                value={comment}
                onChange={(e) => setComment(e.target.value)}
                required
              />
              <span className="reviews-character-count">
                {comment.length}/255
              </span>
            </div>



            <div className="reviews-form-actions">
              <button type="submit" className="primary-button" disabled={busy}>
                {editingId ? "Išsaugoti pakeitimus" : "Paskelbti atsiliepimą"}
              </button>

              {editingId && (
                <button
                  type="button"
                  className="reviews-cancel-button"
                  onClick={resetForm}
                >
                  Atšaukti
                </button>
              )}
            </div>
          </form>
        )}
      </section>

      {error && <p className="reviews-error" role="alert">{error}</p>}
      {success && <p role="status">{success}</p>}
      <section className="reviews-list-section">
        <div className="reviews-section-heading">
          <p className="home-subtitle">KĄ SAKO KLIENTAI</p>
          <h2>Visi atsiliepimai</h2>
        </div>

        {loading ? <p>Kraunami atsiliepimai...</p> : reviews.length === 0 ? (
          <div className="reviews-empty">
            <span>☆</span>
            <h3>Atsiliepimų dar nėra</h3>
            <p>Būkite pirmieji, kurie pasidalins savo patirtimi!</p>
          </div>
        ) : (
          <div className="reviews-grid">
            {reviews.map((review) => {
              const isOwner =
                user?.role === "customer" && String(user.id) === String(review.userId);

              return (
                <article className="review-card" key={review.id}>
                  <div className="review-card-top">
                    <div className="review-author">
                      <div className="review-avatar">
                        {(review.userName || "K").charAt(0).toUpperCase()}
                      </div>

                      <div>
                        <h3>{review.userName || "Klientas"}</h3>
                        <span>
                          {new Date(review.date).toLocaleDateString("lt-LT")}
                        </span>
                      </div>
                    </div>

                    {renderStars(review.rating)}
                  </div>



                  <p className="review-comment">{review.comment}</p>

                  {isOwner && (
                    <div className="review-actions">
                      <button
                        type="button"
                        disabled={busy}
                        onClick={() => handleEdit(review)}
                      >
                        Redaguoti
                      </button>
                      <button
                        type="button"
                        className="review-delete-button"
                        disabled={busy}
                        onClick={() => handleDelete(review)}
                      >
                        Ištrinti
                      </button>
                    </div>
                  )}
                </article>
              );
            })}
          </div>
        )}
      </section>
    </main>
  );
}

export default Reviews;
