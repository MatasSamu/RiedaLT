import { initialCars } from "../data/mockReservations";
import { API_URL } from "./api";

const storageKey = "riedalt-cars";
const API_ORIGIN = new URL(API_URL).origin;

function addCarImage(car) {
  const manufacturer = (car.manufacturer || car.brand || "").toLocaleLowerCase();
  const model = car.model.toLocaleLowerCase();
  const matchingCar = initialCars.find(
    (item) =>
      (item.manufacturer || item.brand).toLocaleLowerCase() === manufacturer &&
      item.model.toLocaleLowerCase() === model,
  );
  const storedImage = car.image
    ? new URL(car.image, API_ORIGIN)
    : null;
  const localImage =
    storedImage?.origin === API_ORIGIN &&
    storedImage.pathname.startsWith("/car-images/")
      ? storedImage.toString()
      : null;

  return {
    ...car,
    brand: car.manufacturer || car.brand || "",
    image: car.photoUrl
      ? new URL(car.photoUrl, API_ORIGIN).toString()
      : localImage ||
        (matchingCar?.image
          ? new URL(matchingCar.image, API_ORIGIN).toString()
          : undefined),
  };
}

async function carRequest(path = "") {
  const response = await fetch(`${API_URL}/cars${path}`, {
    credentials: "include",
  });
  const data = await response.json().catch(() => null);

  if (response.status === 404 && path) {
    return null;
  }

  if (!response.ok) {
    throw new Error(
      data?.message || data?.detail || `API klaida: ${response.status}`,
    );
  }

  return data;
}

async function fleetRequest(path = "", options = {}) {
  const response = await fetch(`${API_URL}/cars${path}`, {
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
      data?.message || data?.detail || `API klaida: ${response.status}`,
    );
  }

  return data;
}

export function getDbCars() {
  return carRequest().then((cars) => cars.map(addCarImage));
}

export function getDbCar(id) {
  return carRequest(`/${encodeURIComponent(id)}`).then((car) =>
    car ? addCarImage(car) : null,
  );
}

export function getManagedCars() {
  return fleetRequest("/management").then((cars) => cars.map(addCarImage));
}

export function createFleetCar(car) {
  return fleetRequest("", {
    method: "POST",
    body: JSON.stringify(car),
  }).then(addCarImage);
}

export function updateFleetCar(id, car) {
  return fleetRequest(`/${encodeURIComponent(id)}`, {
    method: "PUT",
    body: JSON.stringify(car),
  }).then(addCarImage);
}

export async function uploadFleetCarPhoto(id, photo) {
  const formData = new FormData();
  formData.append("photo", photo);

  const response = await fetch(
    `${API_URL}/cars/management/${encodeURIComponent(id)}/photo`,
    {
      method: "POST",
      credentials: "include",
      body: formData,
    },
  );
  const data = await response.json().catch(() => null);

  if (!response.ok) {
    throw new Error(
      data?.message || data?.detail || `API klaida: ${response.status}`,
    );
  }

  return addCarImage(data);
}

export function deleteFleetCar(id) {
  return fleetRequest(`/${encodeURIComponent(id)}`, {
    method: "DELETE",
  });
}

export function getCars() {
  const storedCars = localStorage.getItem(storageKey);

  if (!storedCars) {
    return initialCars.map(addCarImage);
  }

  try {
    return JSON.parse(storedCars).map(addCarImage);
  } catch {
    return initialCars.map(addCarImage);
  }
}

export function saveCars(cars) {
  localStorage.setItem(storageKey, JSON.stringify(cars));
}
