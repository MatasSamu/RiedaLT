
export const initialUsers = [
  {
    id: 1,
    firstName: "Matas",
    lastName: "Samulionis",
    email: "matas@gmail.com",
    password: "123456",
    role: "customer",
  },
];

export const initialCars = [
  {
    id: 1,
    brand: "BMW",
    manufacturer: "BMW",
    model: "320d",
    year: 2021,
    pricePerDay: 45,
    mileage: 65000,
    fuelType: "Dyzelinas",
    fuelConsumptionUnit: "l/100 km",
    gearbox: "Automatinė",
    seatCount: 5,
    baggageCapacity: 480,
    fuelConsumption: 4.8,
    vehicleType: "Sedanas",
    image: "/car-images/fallback-bmw.jpg",
  },
  {
    id: 2,
    brand: "Audi",
    manufacturer: "Audi",
    model: "A4",
    year: 2020,
    pricePerDay: 40,
    mileage: 72000,
    fuelType: "Dyzelinas",
    fuelConsumptionUnit: "l/100 km",
    gearbox: "Mechaninė",
    seatCount: 5,
    baggageCapacity: 460,
    fuelConsumption: 5.2,
    vehicleType: "Sedanas",
    image: "/car-images/fallback-audi.jpg",
  },
  {
    id: 3,
    brand: "Mercedes-Benz",
    manufacturer: "Mercedes-Benz",
    model: "C-Class",
    year: 2022,
    pricePerDay: 55,
    mileage: 40000,
    fuelType: "Benzinas",
    fuelConsumptionUnit: "l/100 km",
    gearbox: "Automatinė",
    seatCount: 5,
    baggageCapacity: 455,
    fuelConsumption: 6.1,
    vehicleType: "Sedanas",
    image: "/car-images/fallback-mercedes.jpg",
  },
];

export const initialReservations = [
  {
    id: 1,
    userId: 1,
    carId: 1,
    startDate: "2026-11-10",
    endDate: "2026-11-13",
    totalPrice: 135,
    status: "Patvirtinta",
  },
];

export const initialReviews = [
  {
    id: 1,
    userId: 1,
    carId: 1,
    rating: 5,
    comment: "Puikus automobilis, viskas vyko sklandžiai!",
    date: "2026-11-01",
  },
];
