import { useEffect, useState } from "react";
import { Navigate, useLocation, useNavigate } from "react-router-dom";
import {
  generateReport,
  getReportGenerationForm,
} from "../../services/reportService";
import ReportView from "./ReportView";
import MonthPicker from "../../components/MonthPicker";
import "./Reports.css";

// Ataskaitų generavimo langas – panaudojimo atvejis "Generuoti ataskaitas".
// Pagal navigavimo planą pasiekiamas tik iš Ataskaitų sąrašo lango
// ir grįžtama atgal į jį.

function toMonthValue(date) {
  return `${date.getFullYear()}-${String(date.getMonth() + 1).padStart(2, "0")}`;
}

function getDefaultForm() {
  const now = new Date();
  const from = new Date(now.getFullYear(), now.getMonth() - 5, 1);

  return {
    reportType: "",
    periodFrom: toMonthValue(from),
    periodTo: toMonthValue(now),
    carId: "",
    bodyTypeId: "",
    compareMonths: false,
  };
}

const currentMonth = toMonthValue(new Date());

function ReportGeneration() {
  const location = useLocation();
  const navigate = useNavigate();
  const cameFromList = location.state?.fromReportsList === true;

  const [options, setOptions] = useState(null);
  const [form, setForm] = useState(getDefaultForm);
  const [report, setReport] = useState(null);
  const [loading, setLoading] = useState(true);
  const [generating, setGenerating] = useState(false);
  const [error, setError] = useState("");
  const [notice, setNotice] = useState("");

  // 1–2: Atidaryti / pateikti ataskaitos generavimo formą
  useEffect(() => {
    if (!cameFromList) return;

    let active = true;

    getReportGenerationForm()
      .then((data) => {
        if (!active) return;
        setOptions(data);
        setForm((current) => ({
          ...current,
          reportType: current.reportType || String(data.reportTypes[0]?.id ?? ""),
        }));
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
  }, [cameFromList]);

  if (!cameFromList) {
    return <Navigate to="/admin/reports" replace />;
  }

  // Pasirinkus automobilį, kėbulo tipas priskiriamas automatiškai.
  function handleCarChange(event) {
    const carId = event.target.value;
    const car = options?.cars.find((item) => String(item.id) === carId);

    setForm({
      ...form,
      carId,
      bodyTypeId: car ? String(car.bodyTypeId) : "",
    });
  }

  function handleChange(event) {
    const { name, type, checked, value } = event.target;
    setForm({ ...form, [name]: type === "checkbox" ? checked : value });
  }

  // 3–15: Pasirinkti ataskaitos tipą, laikotarpį ir filtrus
  async function handleSubmit(event) {
    event.preventDefault();
    setError("");
    setNotice("");
    setReport(null);
    setGenerating(true);

    try {
      setReport(await generateReport(form));
    } catch (requestError) {
      if (requestError.status === 404) {
        setNotice(requestError.message);
      } else {
        setError(requestError.message);
      }
    } finally {
      setGenerating(false);
    }
  }

  function backToList() {
    navigate("/admin/reports");
  }

  return (
    <main className="page-container reports-page">
      <div className="page-heading">
        <div>
          <p className="home-subtitle">ADMINISTRAVIMO ZONA</p>
          <h1>Ataskaitos generavimas</h1>
          <p className="page-description">
            Pasirinkite ataskaitos tipą, laikotarpį ir papildomus filtrus.
          </p>
        </div>
        <button type="button" className="secondary-button" onClick={backToList}>
          ← Grįžti į ataskaitų sąrašą
        </button>
      </div>

      <section className="reports-layout">
        <form className="management-card" onSubmit={handleSubmit} noValidate>
          <h2>Ataskaitos parametrai</h2>

          {loading ? (
            <div className="management-empty">Kraunama forma...</div>
          ) : (
            <>
              <label>
                Ataskaitos tipas
                <select
                  name="reportType"
                  value={form.reportType}
                  onChange={handleChange}
                >
                  {options?.reportTypes.map((type) => (
                    <option key={type.id} value={type.id}>
                      {type.id === 1
                        ? "Rezervacijų / užimtumo"
                        : type.name}
                    </option>
                  ))}
                </select>
              </label>

              <div className="form-row">
                <MonthPicker
                  label="Laikotarpis nuo"
                  value={form.periodFrom}
                  max={form.periodTo || currentMonth}
                  onChange={(value) => setForm({ ...form, periodFrom: value })}
                />
                <MonthPicker
                  label="Laikotarpis iki"
                  value={form.periodTo}
                  min={form.periodFrom}
                  max={currentMonth}
                  onChange={(value) => setForm({ ...form, periodTo: value })}
                />
              </div>

              <fieldset className="report-filters">
                <legend>Papildomi filtrai (neprivaloma)</legend>

                <label>
                  Automobilis
                  <select name="carId" value={form.carId} onChange={handleCarChange}>
                    <option value="">Visi automobiliai</option>
                    {options?.cars
                      .filter(
                        (car) =>
                          form.carId ||
                          !form.bodyTypeId ||
                          String(car.bodyTypeId) === form.bodyTypeId,
                      )
                      .map((car) => (
                        <option key={car.id} value={car.id}>
                          {car.name}
                        </option>
                      ))}
                  </select>
                </label>

                <label>
                  Kėbulo tipas
                  <select
                    name="bodyTypeId"
                    value={form.bodyTypeId}
                    onChange={handleChange}
                    disabled={Boolean(form.carId)}
                    title={
                      form.carId
                        ? "Kėbulo tipas priskirtas pagal pasirinktą automobilį."
                        : undefined
                    }
                  >
                    <option value="">Visi kėbulo tipai</option>
                    {options?.bodyTypes.map((type) => (
                      <option key={type.id} value={type.id}>
                        {type.name}
                      </option>
                    ))}
                  </select>
                  {form.carId && (
                    <span className="report-filter-hint">
                      Priskirta pagal pasirinktą automobilį.
                    </span>
                  )}
                </label>
              </fieldset>

              <label className="discount-unlimited-option">
                <input
                  name="compareMonths"
                  type="checkbox"
                  checked={form.compareMonths}
                  onChange={handleChange}
                />
                Palyginti mėnesius ir nustatyti didžiausią pokytį (bent 2 mėn.)
              </label>

              {error && <p className="feedback-error" role="alert">{error}</p>}

              <button
                type="submit"
                className="primary-button"
                disabled={generating}
              >
                {generating ? "Generuojama..." : "Generuoti ataskaitą"}
              </button>
            </>
          )}
        </form>

        <section className="management-card">
          {notice && <p className="feedback-notice" role="status">{notice}</p>}

          {report ? (
            <>
              <p className="feedback-success" role="status">
                Ataskaita sugeneruota ir išsaugota.
              </p>
              <ReportView report={report} />
            </>
          ) : (
            !notice && (
              <div className="management-empty">
                Sugeneruota ataskaita bus parodyta čia.
              </div>
            )
          )}
        </section>
      </section>
    </main>
  );
}

export default ReportGeneration;
