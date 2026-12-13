import { useEffect, useState } from "react";
import { useNavigate } from "react-router-dom";
import { getReport, getReports } from "../../services/reportService";
import ReportView from "./ReportView";
import "./Reports.css";

// Ataskaitų sąrašo langas – panaudojimo atvejis "Peržiūrėti ataskaitas".
// Iš čia (ir tik iš čia) pereinama į Ataskaitų generavimo langą.

function ReportsList() {
  const navigate = useNavigate();
  const [reports, setReports] = useState([]);
  const [emptyMessage, setEmptyMessage] = useState("");
  const [selectedReport, setSelectedReport] = useState(null);
  const [loading, setLoading] = useState(true);
  const [loadingReportId, setLoadingReportId] = useState(null);
  const [error, setError] = useState("");

  // 1–4 / 9: Atidaryti ataskaitų sąrašą
  useEffect(() => {
    let active = true;

    getReports()
      .then((data) => {
        if (!active) return;
        setReports(data.reports);
        setEmptyMessage(data.message ?? "");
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

  // 5–8: Pasirinkti ataskaitą peržiūrai
  async function selectReport(id) {
    setError("");
    setLoadingReportId(id);

    try {
      setSelectedReport(await getReport(id));
    } catch (requestError) {
      setError(requestError.message);
    } finally {
      setLoadingReportId(null);
    }
  }

  function openGeneration() {
    navigate("/admin/reports/generate", {
      state: { fromReportsList: true },
    });
  }

  return (
    <main className="page-container reports-page">
      <div className="page-heading">
        <div>
          <p className="home-subtitle">ADMINISTRAVIMO ZONA</p>
          <h1>Ataskaitos</h1>
          <p className="page-description">
            Peržiūrėkite išsaugotas ataskaitas arba sugeneruokite naują.
          </p>
        </div>
        <span className="role-badge">Administratorius</span>
      </div>

      <section className="reports-layout">
        <section className="management-card">
          <div className="section-heading">
            <h2>Išsaugotos ataskaitos</h2>
            <span>{reports.length} vnt.</span>
          </div>

          <button
            type="button"
            className="primary-button reports-generate-button"
            onClick={openGeneration}
          >
            Generuoti ataskaitą
          </button>

          {error && <p className="feedback-error" role="alert">{error}</p>}

          <div className="discount-list">
            {loading ? (
              <div className="management-empty">Kraunamos ataskaitos...</div>
            ) : reports.length === 0 ? (
              <div className="management-empty">
                {emptyMessage || "Ataskaitų nėra."}
              </div>
            ) : (
              reports.map((report) => (
                <button
                  type="button"
                  key={report.id}
                  className={`discount-item report-list-item ${
                    selectedReport?.id === report.id
                      ? "report-list-item-active"
                      : ""
                  }`}
                  onClick={() => selectReport(report.id)}
                  disabled={loadingReportId !== null}
                >
                  <div>
                    <strong>{report.title}</strong>
                    <p>
                      {report.typeName} · sugeneruota {report.createdAt} ·{" "}
                      {report.createdBy}
                    </p>
                  </div>
                  <span className="code-status">
                    {loadingReportId === report.id ? "Kraunama..." : "Peržiūrėti"}
                  </span>
                </button>
              ))
            )}
          </div>
        </section>

        <section className="management-card">
          {selectedReport ? (
            <ReportView report={selectedReport} />
          ) : (
            <div className="management-empty">
              {reports.length === 0 && !loading
                ? "Ataskaitų nėra. Sugeneruokite pirmąją ataskaitą."
                : "Pasirinkite ataskaitą iš sąrašo, kad pamatytumėte jos informaciją."}
            </div>
          )}
        </section>
      </section>
    </main>
  );
}

export default ReportsList;
