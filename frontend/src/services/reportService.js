import { apiRequest } from "./api";

// Ataskaitų generavimo valdiklis (API: /api/admin/reports/generation)

export function getReportGenerationForm() {
  return apiRequest("/admin/reports/generation/form");
}

export function generateReport({
  reportType,
  periodFrom,
  periodTo,
  carId,
  bodyTypeId,
  compareMonths,
}) {
  return apiRequest("/admin/reports/generation", {
    method: "POST",
    body: JSON.stringify({
      reportType: reportType ? Number(reportType) : null,
      periodFrom: periodFrom || null,
      periodTo: periodTo || null,
      carId: carId ? Number(carId) : null,
      bodyTypeId: bodyTypeId ? Number(bodyTypeId) : null,
      compareMonths: Boolean(compareMonths),
    }),
  });
}

// Ataskaitų peržiūros valdiklis (API: /api/admin/reports)

export function getReports() {
  return apiRequest("/admin/reports");
}

export function getReport(id) {
  return apiRequest(`/admin/reports/${encodeURIComponent(id)}`);
}
