// Pateikia sugeneruotos / pasirinktos ataskaitos informaciją.
// Naudojama Ataskaitų generavimo lange ir Ataskaitų sąrašo lange.

const OCCUPANCY_REPORT = 1;

const monthNames = [
  "sausis", "vasaris", "kovas", "balandis", "gegužė", "birželis",
  "liepa", "rugpjūtis", "rugsėjis", "spalis", "lapkritis", "gruodis",
];

function formatMonth(value) {
  const [year, month] = value.split("-");
  return `${year} m. ${monthNames[Number(month) - 1]}`;
}

function formatMoney(value) {
  return `${Number(value ?? 0).toFixed(2)} €`;
}

function formatPercent(value) {
  return `${Number(value ?? 0).toFixed(2)} %`;
}

function formatPeriod(from, to) {
  if (!from || !to) return "–";
  return `${from} – ${to}`;
}

function ReportView({ report }) {
  const content = report.content;
  const isOccupancy = report.typeId === OCCUPANCY_REPORT;
  const months = content?.months ?? [];
  const change = content?.biggestChange;
  const filters = content?.filters;

  const totals = months.reduce(
    (sum, month) => ({
      occupiedDays: sum.occupiedDays + (month.occupiedDays ?? 0),
      paymentsSum: sum.paymentsSum + Number(month.paymentsSum ?? 0),
      paymentsCount: sum.paymentsCount + (month.paymentsCount ?? 0),
    }),
    { occupiedDays: 0, paymentsSum: 0, paymentsCount: 0 },
  );

  const formatValue = (value) =>
    isOccupancy ? formatPercent(value) : formatMoney(value);

  return (
    <article className="report-view">
      <header className="report-view-header">
        <div>
          <p className="home-subtitle">{report.typeName} ataskaita</p>
          <h2>{report.title}</h2>
        </div>
        <span className="role-badge">Nr. {report.id}</span>
      </header>

      <dl className="report-meta">
        <div>
          <dt>Laikotarpis</dt>
          <dd>{formatPeriod(report.periodFrom, report.periodTo)}</dd>
        </div>
        <div>
          <dt>Sugeneruota</dt>
          <dd>{report.createdAt}</dd>
        </div>
        <div>
          <dt>Sugeneravo</dt>
          <dd>{report.createdBy}</dd>
        </div>
        <div>
          <dt>Filtrai</dt>
          <dd>
            {filters
              ? [
                  filters.carName ?? "Visi automobiliai",
                  filters.bodyTypeName
                    ? `kėbulas: ${filters.bodyTypeName}`
                    : null,
                  `${filters.carCount} automob.`,
                ]
                  .filter(Boolean)
                  .join(" · ")
              : "–"}
          </dd>
        </div>
      </dl>

      {!content ? (
        <p className="management-empty">
          Šios ataskaitos duomenys neišsaugoti.
        </p>
      ) : (
        <>
          <div className="report-table-wrapper">
            <table className="report-table">
              <thead>
                {isOccupancy ? (
                  <tr>
                    <th>Mėnuo</th>
                    <th>Užimtos nuomos dienos</th>
                    <th>Užimtumo procentas</th>
                  </tr>
                ) : (
                  <tr>
                    <th>Mėnuo</th>
                    <th>Mokėjimų skaičius</th>
                    <th>Apmokėtų mokėjimų suma</th>
                    <th>Vidutinis mokėjimas</th>
                  </tr>
                )}
              </thead>
              <tbody>
                {months.map((month) =>
                  isOccupancy ? (
                    <tr key={month.month}>
                      <td>{formatMonth(month.month)}</td>
                      <td>{month.occupiedDays}</td>
                      <td>
                        <div className="report-bar">
                          <span
                            style={{
                              width: `${Math.min(month.occupancyPercent, 100)}%`,
                            }}
                          />
                        </div>
                        {formatPercent(month.occupancyPercent)}
                      </td>
                    </tr>
                  ) : (
                    <tr key={month.month}>
                      <td>{formatMonth(month.month)}</td>
                      <td>{month.paymentsCount}</td>
                      <td>{formatMoney(month.paymentsSum)}</td>
                      <td>{formatMoney(month.averagePayment)}</td>
                    </tr>
                  ),
                )}
              </tbody>
              <tfoot>
                {isOccupancy ? (
                  <tr>
                    <th>Iš viso</th>
                    <th>{totals.occupiedDays}</th>
                    <th />
                  </tr>
                ) : (
                  <tr>
                    <th>Iš viso</th>
                    <th>{totals.paymentsCount}</th>
                    <th>{formatMoney(totals.paymentsSum)}</th>
                    <th>
                      {formatMoney(
                        totals.paymentsCount
                          ? totals.paymentsSum / totals.paymentsCount
                          : 0,
                      )}
                    </th>
                  </tr>
                )}
              </tfoot>
            </table>
          </div>

          {change && (
            <section className="report-change">
              <h3>Didžiausias pokytis</h3>
              <p>
                {change.metric}: {formatMonth(change.fromMonth)} →{" "}
                {formatMonth(change.toMonth)}
              </p>
              <p>
                {formatValue(change.fromValue)} → {formatValue(change.toValue)}{" "}
                <strong
                  className={
                    change.change >= 0 ? "report-change-up" : "report-change-down"
                  }
                >
                  ({change.change >= 0 ? "+" : ""}
                  {isOccupancy
                    ? `${Number(change.change).toFixed(2)} p. p.`
                    : formatMoney(change.change)}
                  {change.changePercent !== null &&
                    change.changePercent !== undefined &&
                    `, ${change.changePercent >= 0 ? "+" : ""}${Number(
                      change.changePercent,
                    ).toFixed(2)} %`}
                  )
                </strong>
              </p>
            </section>
          )}
        </>
      )}
    </article>
  );
}

export default ReportView;
