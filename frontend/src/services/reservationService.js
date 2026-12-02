import { initialReservations } from "../data/mockReservations";
import { getCars } from "./carService";
import {
  validateDiscountCode,
  getDiscountCodes,
  saveDiscountCodes,
} from "./discountService";
import {
  calculatePrice,
  applyPriceDiscount,
} from "./pricingService";

const STORAGE_KEY = "riedalt_reservations";

function getAllReservations() {
  const savedReservations = localStorage.getItem(STORAGE_KEY);

  if (savedReservations) {
    return JSON.parse(savedReservations);
  }

  localStorage.setItem(
    STORAGE_KEY,
    JSON.stringify(initialReservations)
  );

  return initialReservations;
}

export function getReservationsByUser(userId) {
  return getAllReservations().filter(
    reservation => Number(reservation.userId) === Number(userId)
  );
}

export function getReservationById(id) {
  return getAllReservations().find(
    reservation => reservation.id === Number(id)
  );
}

function saveReservations(reservations) {
  localStorage.setItem(
    STORAGE_KEY,
    JSON.stringify(reservations)
  );
}

function getTodayDate() {
  const today = new Date();

  const year = today.getFullYear();
  const month = String(today.getMonth() + 1).padStart(2, "0");
  const day = String(today.getDate()).padStart(2, "0");

  return `${year}-${month}-${day}`;
}

export function calculateRentalPrice(carId, startDate, endDate) {
  const car = getCars().find(
    item => item.id === Number(carId)
  );

  if (!car) {
    throw new Error("Automobilis nerastas.");
  }

  if (!startDate || !endDate) {
    throw new Error("Pasirinkite abi nuomos datas.");
  }

  const start = new Date(`${startDate}T00:00:00Z`);
  const end = new Date(`${endDate}T00:00:00Z`);

  if (
    Number.isNaN(start.getTime()) ||
    Number.isNaN(end.getTime()) ||
    start.toISOString().slice(0, 10) !== startDate ||
    end.toISOString().slice(0, 10) !== endDate
  ) {
    throw new Error("Neteisingai pasirinktos nuomos datos.");
  }

  if (startDate < getTodayDate()) {
    throw new Error("Negalima rezervuoti automobilio praeities data.");
  }

  if (endDate <= startDate) {
    throw new Error("Nuomos pabaiga turi būti vėlesnė už pradžią.");
  }

  const rentalDays = (end - start) / (1000 * 60 * 60 * 24);

  return rentalDays * car.pricePerDay;
}

export async function createReservation({
  userId,
  carId,
  startDate,
  endDate,
  services = [],
  discountCode = "",
  expectedTotalPrice,
}) {
  const car = getCars().find(
    item => item.id === Number(carId)
  );

  if (!car) {
    throw new Error("Automobilis nerastas.");
  }

  const price = await calculatePrice({
    carId,
    startDate,
    endDate,
    services,
  });

  const reservations = getAllReservations();

  if (isCarReserved(carId, startDate, endDate)) {
    throw new Error(
      "Šis automobilis pasirinktomis datomis jau rezervuotas."
    );
  }

  const originalPrice = price.totalPrice;

  let discountAmount = 0;
  let appliedDiscountCode = null;

  if (discountCode.trim()) {
    const discount = validateDiscountCode(discountCode);

    discountAmount = Number(discount.amount);
    appliedDiscountCode = discount.code;
  }

  const totalPrice = applyPriceDiscount(
    originalPrice,
    discountAmount
  );

  if (
    expectedTotalPrice !== undefined &&
    totalPrice !== expectedTotalPrice
  ) {
    throw new Error(
      "Nuomos kaina pasikeitė. Apskaičiuokite kainą iš naujo."
    );
  }

  const newReservation = {
    id: Math.max(0, ...reservations.map(item => item.id)) + 1,
    userId: Number(userId),
    carId: Number(carId),
    startDate,
    endDate,
    rentalDays: price.rentalDays,
    rentalPrice: price.rentalPrice,
    tariffAdjustment: price.tariffAdjustment,
    servicesPrice: price.servicesPrice,
    services: price.services,
    originalPrice,
    discountCode: appliedDiscountCode,
    discountAmount,
    totalPrice,
    status: "Patvirtinta",
  };

  saveReservations([...reservations, newReservation]);

  if (appliedDiscountCode) {
    const codes = getDiscountCodes();

    const updatedCodes = codes.map(item =>
      item.code === appliedDiscountCode
        ? { ...item, uses: (item.uses || 0) + 1 }
        : item
    );

    saveDiscountCodes(updatedCodes);
  }

  return newReservation;
}

export function cancelReservation(id) {
  const reservations = getAllReservations();

  const reservation = reservations.find(
    item => item.id === Number(id)
  );

  if (!reservation) {
    throw new Error("Rezervacija nerasta.");
  }

  if (reservation.status === "Atšaukta") {
    throw new Error("Ši rezervacija jau atšaukta.");
  }

  const updatedReservations = reservations.map(item =>
    item.id === Number(id)
      ? { ...item, status: "Atšaukta" }
      : item
  );

  saveReservations(updatedReservations);

  return updatedReservations;
}

export function updateReservation(id, { startDate, endDate }) {
  const reservations = getAllReservations();

  const reservation = reservations.find(
    item => item.id === Number(id)
  );

  if (!reservation) {
    throw new Error("Rezervacija nerasta.");
  }

  if (reservation.status === "Atšaukta") {
    throw new Error("Atšauktos rezervacijos redaguoti negalima.");
  }

  // Laikinas apribojimas iki redagavimo API realizacijos.
  if (Array.isArray(reservation.services)) {
    throw new Error(
      "Šios rezervacijos redagavimas bus galimas atnaujinus redagavimo funkcionalumą."
    );
  }

  const originalPrice = calculateRentalPrice(
    reservation.carId,
    startDate,
    endDate
  );

  const totalPrice = applyPriceDiscount(
    originalPrice,
    reservation.discountAmount || 0
  );

  const hasConflict = reservations.some(item =>
    item.id !== Number(id) &&
    item.carId === reservation.carId &&
    item.status !== "Atšaukta" &&
    startDate < item.endDate &&
    endDate > item.startDate
  );

  if (hasConflict) {
    throw new Error(
      "Šis automobilis pasirinktomis datomis jau rezervuotas."
    );
  }

  const updatedReservation = {
    ...reservation,
    startDate,
    endDate,
    originalPrice,
    totalPrice,
  };

  saveReservations(
    reservations.map(item =>
      item.id === Number(id)
        ? updatedReservation
        : item
    )
  );

  return updatedReservation;
}

export function isCarReserved(carId, startDate, endDate) {
  if (!carId || !startDate || !endDate || endDate <= startDate) {
    return false;
  }

  return getAllReservations().some(reservation =>
    Number(reservation.carId) === Number(carId) &&
    reservation.status !== "Atšaukta" &&
    startDate < reservation.endDate &&
    endDate > reservation.startDate
  );
}