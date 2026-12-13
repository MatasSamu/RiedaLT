export const API_URL = import.meta.env.VITE_API_URL;

export async function checkApiHealth() {
  const response = await fetch(`${API_URL}/health`);

  if (!response.ok) {
    throw new Error("Nepavyko prisijungti prie API.");
  }

  return await response.json();
}

/**
 * Calls the RiedaLT API with the session cookie.
 * Throws an Error with the server message and HTTP status on failure.
 */
export async function apiRequest(path, options = {}) {
  const response = await fetch(`${API_URL}${path}`, {
    ...options,
    credentials: "include",
    headers: {
      "Content-Type": "application/json",
      ...options.headers,
    },
  });

  const data =
    response.status === 204 ? null : await response.json().catch(() => null);

  if (!response.ok) {
    const validationMessage = data?.errors && !Array.isArray(data.errors)
      ? Object.values(data.errors).flat()[0]
      : null;
    const error = new Error(
      data?.message ||
        validationMessage ||
        data?.detail ||
        `API klaida: ${response.status}`,
    );
    error.status = response.status;
    error.errors = Array.isArray(data?.errors) ? data.errors : [];
    throw error;
  }

  return data;
}
