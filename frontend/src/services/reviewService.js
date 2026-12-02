import { API_URL } from "./api";
async function request(path = "", options = {}) {
  const response = await fetch(`${API_URL}/reviews${path}`, {
    ...options, credentials: "include",
    headers: { "Content-Type": "application/json", ...options.headers },
  });
  const data = await response.json().catch(() => null);
  if (!response.ok) throw new Error(data?.message || `Atsiliepimų API klaida: ${response.status}`);
  return data;
}
export const getReviews = () => request();
export const addReview = (review) => request("", { method: "POST", body: JSON.stringify(review) });
export const updateReview = (id, changes) => request(`/${id}`, { method: "PUT", body: JSON.stringify(changes) });
export const deleteReview = (id) => request(`/${id}`, { method: "DELETE" });
