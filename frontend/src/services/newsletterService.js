import { apiRequest } from "./api";

// Naujienlaiškio kūrimo valdiklis (API: /api/newsletters)

export function getNewsletters() {
  return apiRequest("/newsletters");
}

export function getNewsletter(id) {
  return apiRequest(`/newsletters/${encodeURIComponent(id)}`);
}

export function createNewsletter({ topic, title, text }) {
  return apiRequest("/newsletters", {
    method: "POST",
    body: JSON.stringify({ topic, title, text }),
  });
}

export function updateNewsletter(id, { topic, title, text }) {
  return apiRequest(`/newsletters/${encodeURIComponent(id)}`, {
    method: "PUT",
    body: JSON.stringify({ topic, title, text }),
  });
}

export function deleteNewsletter(id) {
  return apiRequest(`/newsletters/${encodeURIComponent(id)}`, {
    method: "DELETE",
  });
}
