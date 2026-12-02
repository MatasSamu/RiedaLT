import { API_URL } from "./api";

async function pricingRequest(endpoint, options = {}) {
  const response = await fetch(`${API_URL}/pricing/${endpoint}`, {
    ...options,
    credentials: "include",
    headers: {
      "Content-Type": "application/json",
      ...options.headers,
    },
  });

  const data = await response.json().catch(() => null);

  if (!response.ok) {
    throw new Error(
      data?.message || "Nepavyko apskaičiuoti nuomos kainos."
    );
  }

  return data;
}

export async function getAvailableServices() {
  return await pricingRequest("services");
}

export async function calculatePrice({
  carId,
  startDate,
  endDate,
  services = [],
}) {
  return await pricingRequest("calculate", {
    method: "POST",
    body: JSON.stringify({
      carId: Number(carId),
      startDate,
      endDate,
      services,
    }),
  });
}

export function applyPriceDiscount(price, discountAmount = 0) {
  return Math.round(
    price * (1 - Number(discountAmount) / 100) * 100
  ) / 100;
}