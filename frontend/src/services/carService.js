import { initialCars } from "../data/mockReservations";
import { API_URL } from "./api";

const storageKey = "riedalt-cars";

function addCarImage(car) {
  const manufacturer = (car.manufacturer || car.brand || "").toLocaleLowerCase();
  const model = car.model.toLocaleLowerCase();
  const matchingCar = initialCars.find(
    (item) =>
      (item.manufacturer || item.brand).toLocaleLowerCase() === manufacturer &&
      item.model.toLocaleLowerCase() === model,
  );

  return { ...car, image: matchingCar?.image };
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

export function getDbCars() {
  return carRequest().then((cars) => cars.map(addCarImage));
}

export function getDbCar(id) {
  return carRequest(`/${encodeURIComponent(id)}`).then((car) =>
    car ? addCarImage(car) : null,
  );
}

export function getCars() {
  const storedCars = localStorage.getItem(storageKey);

  if (!storedCars) {
    return initialCars;
  }

  try {
    return JSON.parse(storedCars);
  } catch {
    return initialCars;
  }
}

export function saveCars(cars) {
  localStorage.setItem(storageKey, JSON.stringify(cars));
}
