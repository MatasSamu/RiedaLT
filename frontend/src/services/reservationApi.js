import { API_URL } from "./api";

async function request(path = "", options = {}) {
  const response = await fetch(`${API_URL}/reservations${path}`, {
    ...options,
    credentials: "include",
    headers: {
      "Content-Type": "application/json",
    },
  });

  const data = await response.json().catch(() => null);

  if (!response.ok) {
    throw new Error(
      data?.message || `API klaida: ${response.status}`
    );
  }

  return data;
}

export const createDbReservation = (data) =>
  request("", {
    method: "POST",
    body: JSON.stringify(data),
  });

export const getDbReservations = () => request();

export const getDbReservation = (id) =>
  request(`/${id}`);

export const cancelPending = (id) =>
  request(`/${id}/cancel-pending`, {
    method: "POST",
  });

export const checkAvailability = (
  carId,
  startDate,
  endDate,
  reservationId
) =>
  request(
    `/availability?${new URLSearchParams({
      carId,
      startDate,
      endDate,
      ...(reservationId ? { reservationId } : {}),
    })}`
  );

export const updateDbReservation = (id, data) =>
  request(`/${id}`, {
    method: "PUT",
    body: JSON.stringify(data),
  });

export const previewDbDiscount = (id, code) =>
  request(`/${id}/discount`, {
    method: "POST",
    body: JSON.stringify({ code }),
  });