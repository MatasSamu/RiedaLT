import { useEffect, useRef, useState } from "react";
import {
  createFleetCar,
  deleteFleetCar,
  getManagedCars,
  uploadFleetCarPhoto,
  updateFleetCar,
} from "../services/carService";

const emptyCar = {
  manufacturer: "",
  model: "",
  year: "",
  pricePerDay: "",
  mileage: "",
  licensePlate: "",
  vinCode: "",
  fuelType: "",
  gearbox: "",
  seatCount: "",
  baggageCapacity: "",
  fuelConsumption: "",
  vehicleType: "",
  status: "Laisva",
};

function EmployeeCars() {
  const [cars, setCars] = useState([]);
  const [form, setForm] = useState(emptyCar);
  const [editingId, setEditingId] = useState(null);
  const [error, setError] = useState("");
  const [search, setSearch] = useState("");
  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [photoFile, setPhotoFile] = useState(null);
  const photoInputRef = useRef(null);

  useEffect(() => {
    let active = true;

    getManagedCars()
      .then((data) => {
        if (active) setCars(data);
      })
      .catch((requestError) => {
        if (active) setError(requestError.message);
      })
      .finally(() => {
        if (active) setLoading(false);
      });

    return () => {
      active = false;
    };
  }, []);

  const filteredCars = cars.filter((car) =>
    `${car.manufacturer || car.brand} ${car.model}`
      .toLowerCase()
      .includes(search.toLowerCase()),
  );

  function handleChange(event) {
    setForm({ ...form, [event.target.name]: event.target.value });
  }

  function clearPhotoSelection() {
    setPhotoFile(null);
    if (photoInputRef.current) {
      photoInputRef.current.value = "";
    }
  }

  async function handleSubmit(event) {
    event.preventDefault();

    const requiredFields = [
      "manufacturer",
      "model",
      "year",
      "pricePerDay",
      "mileage",
      "licensePlate",
      "vinCode",
      "fuelType",
      "gearbox",
      "seatCount",
      "baggageCapacity",
      "fuelConsumption",
      "vehicleType",
      "status",
    ];

    if (requiredFields.some((field) => !String(form[field] ?? "").trim())) {
      setError("Užpildykite visus privalomus automobilio duomenis.");
      return;
    }

    if (
      Number(form.year) < 1900 ||
      Number(form.pricePerDay) <= 0 ||
      Number(form.mileage) < 0 ||
      Number(form.seatCount) < 1 ||
      Number(form.baggageCapacity) < 0 ||
      Number(form.fuelConsumption) <= 0
    ) {
      setError("Patikrinkite įvestus skaitinius duomenis.");
      return;
    }

    const car = {
      manufacturer: form.manufacturer.trim(),
      model: form.model.trim(),
      year: Number(form.year),
      pricePerDay: Number(form.pricePerDay),
      mileage: Number(form.mileage),
      licensePlate: form.licensePlate.trim(),
      vinCode: form.vinCode.trim(),
      seatCount: Number(form.seatCount),
      baggageCapacity: Number(form.baggageCapacity),
      fuelConsumption: Number(form.fuelConsumption),
      fuelType: form.fuelType,
      gearbox: form.gearbox,
      vehicleType: form.vehicleType,
      status: form.status,
    };

    setSaving(true);
    setError("");
    let savedCar = null;
    let photoUploaded = false;

    try {
      if (editingId) {
        savedCar = await updateFleetCar(editingId, car);
      } else {
        savedCar = await createFleetCar(car);
      }

      if (photoFile) {
        await uploadFleetCarPhoto(savedCar.id, photoFile);
        photoUploaded = true;
      }

      setCars(await getManagedCars());
      setForm(emptyCar);
      setEditingId(null);
      clearPhotoSelection();
    } catch (requestError) {
      if (savedCar) {
        setEditingId(savedCar.id);
        try {
          setCars(await getManagedCars());
        } catch (refreshError) {
          setError(
            `${requestError.message} Nepavyko atnaujinti sąrašo: ${refreshError.message}`,
          );
          return;
        }
      }

      setError(
        savedCar && photoFile && !photoUploaded
          ? `Automobilio duomenys išsaugoti, bet nuotraukos įkelti nepavyko: ${requestError.message}`
          : requestError.message,
      );
    } finally {
      setSaving(false);
    }
  }

  function editCar(car) {
    setEditingId(car.id);
    clearPhotoSelection();
    setForm({
      ...emptyCar,
      ...car,
      manufacturer: car.manufacturer || car.brand || "",
    });
    setError("");
    window.scrollTo({ top: 0, behavior: "smooth" });
  }

  async function removeCar(id) {
    if (!window.confirm("Ar tikrai norite pašalinti šį automobilį?")) {
      return;
    }

    setError("");
    try {
      await deleteFleetCar(id);
      setCars(await getManagedCars());
    } catch (requestError) {
      setError(requestError.message);
    }
  }

  function cancelEdit() {
    setForm(emptyCar);
    setEditingId(null);
    clearPhotoSelection();
    setError("");
  }

  return (
    <main className="page-container">
      <div className="page-heading">
        <div>
          <p className="home-subtitle">DARBUOTOJO ZONA</p>
          <h1>Automobilių valdymas</h1>
          <p className="page-description">
            Pridėkite, redaguokite arba pašalinkite nuomos automobilius.
          </p>
        </div>
        <span className="role-badge">Darbuotojas</span>
      </div>

      <section className="management-layout">
        <form className="management-card" onSubmit={handleSubmit}>
          <h2>{editingId ? "Redaguoti automobilį" : "Sukurti automobilį"}</h2>
          <label>
            Gamintojas *
            <input name="manufacturer" value={form.manufacturer} onChange={handleChange} required />
          </label>
          <label>
            Modelis *
            <input name="model" value={form.model} onChange={handleChange} required />
          </label>
          <div className="form-row">
            <label>
              Valstybinis numeris *
              <input
                name="licensePlate"
                value={form.licensePlate}
                onChange={handleChange}
                required
              />
            </label>
            <label>
              VIN kodas *
              <input
                name="vinCode"
                value={form.vinCode}
                onChange={handleChange}
                required
              />
            </label>
            <label>
              Automobilio nuotrauka (JPEG, PNG arba WEBP, iki 5 MB)
              <input
                ref={photoInputRef}
                type="file"
                accept="image/jpeg,image/png,image/webp"
                onChange={(event) =>
                  setPhotoFile(event.target.files?.[0] ?? null)
                }
              />
            </label>
            {photoFile && (
              <p className="form-hint">
                Pasirinkta: {photoFile.name}
              </p>
            )}
          </div>
          <div className="form-row">
            <label>
              Metai *
              <input
                name="year"
                type="number"
                min="1900"
                value={form.year}
                onChange={handleChange}
                required
              />
            </label>
            <label>
              Kaina už dieną (€) *
              <input
                name="pricePerDay"
                type="number"
                min="0.01"
                step="0.01"
                value={form.pricePerDay}
                onChange={handleChange}
                required
              />
            </label>
          </div>
          <div className="form-row">
            <label>
              Rida (km) *
              <input
                name="mileage"
                type="number"
                min="0"
                value={form.mileage}
                onChange={handleChange}
                required
              />
            </label>
            <label>
              Kuro / energijos sąnaudos ({form.fuelType.toLocaleLowerCase("lt-LT") === "elektra" ? "kWh/100 km" : "l/100 km"}) *
              <input
                name="fuelConsumption"
                type="number"
                min="0.01"
                step="0.01"
                value={form.fuelConsumption}
                onChange={handleChange}
                required
              />
            </label>
          </div>
          <div className="form-row">
            <label>
              Kuro tipas *
              <select name="fuelType" value={form.fuelType} onChange={handleChange} required>
                <option value="">Pasirinkite</option>
                <option value="benzinas">Benzinas</option>
                <option value="dyzelinas">Dyzelinas</option>
                <option value="elektra">Elektra</option>
                <option value="hibridas">Hibridas</option>
              </select>
            </label>
            <label>
              Pavarų dėžė *
              <select name="gearbox" value={form.gearbox} onChange={handleChange} required>
                <option value="">Pasirinkite</option>
                <option value="Mechaninė">Mechaninė</option>
                <option value="Automatinė">Automatinė</option>
              </select>
            </label>
          </div>
          <div className="form-row">
            <label>
              Sėdimų vietų skaičius *
              <input
                name="seatCount"
                type="number"
                min="1"
                value={form.seatCount}
                onChange={handleChange}
                required
              />
            </label>
            <label>
              Bagažinės talpa (l) *
              <input
                name="baggageCapacity"
                type="number"
                min="0"
                value={form.baggageCapacity}
                onChange={handleChange}
                required
              />
            </label>
          </div>
          <label>
            Automobilio tipas *
            <select name="vehicleType" value={form.vehicleType} onChange={handleChange} required>
              <option value="">Pasirinkite</option>
              <option value="Hečbekas">Hečbekas</option>
              <option value="Kupė">Kupė</option>
              <option value="Kabrioletas">Kabrioletas</option>
              <option value="Universalas">Universalas</option>
              <option value="Sedanas">Sedanas</option>
            </select>
          </label>
          <label>
            Automobilio būklė *
            <select name="status" value={form.status} onChange={handleChange} required>
              <option value="Laisva">Laisva</option>
              <option value="Rezervuota">Rezervuota</option>
              <option value="Tvarkoma">Tvarkoma</option>
              <option value="Kita">Kita</option>
            </select>
          </label>
          {error && <p className="error-message">{error}</p>}
          <div className="form-actions">
            <button type="submit" className="primary-button">
              {saving
                ? "Saugoma..."
                : editingId
                  ? "Išsaugoti pakeitimus"
                  : "Pridėti automobilį"}
            </button>
            {editingId && (
              <button type="button" className="secondary-button" onClick={cancelEdit}>
                Atšaukti
              </button>
            )}
          </div>
        </form>

        <section className="management-card">
          <div className="section-heading">
            <h2>Automobilių sąrašas</h2>
            <span>
              {filteredCars.length} / {cars.length} vnt.
            </span>
          </div>
          <label className="car-search">
            <span>Ieškoti automobilio</span>
            <input
              type="search"
              placeholder="Markė arba modelis..."
              value={search}
              onChange={(event) => setSearch(event.target.value)}
            />
          </label>
          {error && <p className="error-message" role="alert">{error}</p>}
          <div className="management-list">
            {loading ? (
              <div className="management-empty">Kraunami automobiliai...</div>
            ) : error && cars.length === 0 ? (
              <div className="management-empty" role="alert">{error}</div>
            ) : filteredCars.length === 0 ? (
              <div className="management-empty">
                Automobilių pagal paiešką nerasta.
              </div>
            ) : (
              filteredCars.map((car) => (
              <article className="management-item" key={car.id}>
                <div className="management-car-image">
                  {car.image ? (
                    <img
                      src={car.image}
                      alt={`${car.manufacturer || car.brand} ${car.model}`}
                    />
                  ) : (
                    <span>{car.manufacturer || car.brand}</span>
                  )}
                </div>
                <div>
                  <h3>
                    {car.manufacturer || car.brand} {car.model}
                  </h3>
                  <p>
                    {car.year} m. · {car.pricePerDay} € / diena
                  </p>
                  <p>Būklė: {car.status}</p>
                </div>
                <div className="item-actions">
                  <button type="button" className="link-button" onClick={() => editCar(car)}>
                    Redaguoti
                  </button>
                  <button type="button" className="danger-button" onClick={() => removeCar(car.id)}>
                    Šalinti
                  </button>
                </div>
              </article>
              ))
            )}
          </div>
        </section>
      </section>
    </main>
  );
}

export default EmployeeCars;
