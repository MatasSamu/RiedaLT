import { API_URL } from "./api";

async function request(path, body) {
  const response = await fetch(
    `${API_URL}/payments/stripe/${path}`,
    {
      method: "POST",
      credentials: "include",

      headers: {
        "Content-Type": "application/json",
      },

      body: JSON.stringify(body),
    }
  );

  const data = await response.json().catch(() => null);

  if (!response.ok) {
    throw new Error(
      data?.message || `Stripe API klaida: ${response.status}`
    );
  }

  return data;
}

export function createStripeCheckout(
  reservationId,
  discountCode,
  expectedTotal
) {
  return request("checkout", {
    reservationId: Number(reservationId),
    discountCode: discountCode || null,
    expectedTotal: Number(expectedTotal),
  });
}

export function confirmStripePayment(
  reservationId,
  sessionId = null
) {
  return request("confirm", {
    reservationId: Number(reservationId),
    sessionId,
  });
}