export const API_URL = import.meta.env.VITE_API_URL;

export async function checkApiHealth() {
  const response = await fetch(`${API_URL}/health`);

  if (!response.ok) {
    throw new Error("Nepavyko prisijungti prie API.");
  }

  return await response.json();
}