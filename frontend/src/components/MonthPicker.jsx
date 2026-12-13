import { useEffect, useId, useRef, useState } from "react";
import "./MonthPicker.css";

// Mėnesio pasirinkimas iš kalendoriaus (tik metai ir mėnuo).
// value / min / max formatas: "YYYY-MM".

const monthNames = [
  "Sausis", "Vasaris", "Kovas", "Balandis", "Gegužė", "Birželis",
  "Liepa", "Rugpjūtis", "Rugsėjis", "Spalis", "Lapkritis", "Gruodis",
];

const shortMonthNames = [
  "Sau", "Vas", "Kov", "Bal", "Geg", "Bir",
  "Lie", "Rgp", "Rgs", "Spa", "Lap", "Gru",
];

function toValue(year, monthIndex) {
  return `${year}-${String(monthIndex + 1).padStart(2, "0")}`;
}

function formatValue(value) {
  if (!value) return "Pasirinkite mėnesį";
  const [year, month] = value.split("-");
  return `${year} m. ${monthNames[Number(month) - 1].toLowerCase()}`;
}

function MonthPicker({ label, value, onChange, min, max }) {
  const [open, setOpen] = useState(false);
  const [year, setYear] = useState(() =>
    Number((value || max || "").slice(0, 4)) || new Date().getFullYear(),
  );
  const containerRef = useRef(null);
  const labelId = useId();

  useEffect(() => {
    if (!open) return;

    function handlePointerDown(event) {
      if (!containerRef.current?.contains(event.target)) setOpen(false);
    }

    function handleKeyDown(event) {
      if (event.key === "Escape") setOpen(false);
    }

    document.addEventListener("pointerdown", handlePointerDown);
    document.addEventListener("keydown", handleKeyDown);

    return () => {
      document.removeEventListener("pointerdown", handlePointerDown);
      document.removeEventListener("keydown", handleKeyDown);
    };
  }, [open]);

  function toggle() {
    if (!open && value) setYear(Number(value.slice(0, 4)));
    setOpen(!open);
  }

  function isDisabled(monthValue) {
    return (min && monthValue < min) || (max && monthValue > max);
  }

  const minYear = min ? Number(min.slice(0, 4)) : -Infinity;
  const maxYear = max ? Number(max.slice(0, 4)) : Infinity;

  return (
    <div className="month-picker" ref={containerRef}>
      <span className="month-picker-label" id={labelId}>
        {label}
      </span>

      <button
        type="button"
        className="month-picker-trigger"
        onClick={toggle}
        aria-haspopup="dialog"
        aria-expanded={open}
        aria-labelledby={labelId}
      >
        <span>{formatValue(value)}</span>
        <svg viewBox="0 0 24 24" aria-hidden="true">
          <rect x="3" y="5" width="18" height="16" rx="2" />
          <path d="M3 10h18M8 3v4M16 3v4" />
        </svg>
      </button>

      {open && (
        <div className="month-picker-popover" role="dialog" aria-label={label}>
          <div className="month-picker-header">
            <button
              type="button"
              onClick={() => setYear(year - 1)}
              disabled={year - 1 < minYear}
              aria-label="Ankstesni metai"
            >
              ‹
            </button>
            <strong>{year}</strong>
            <button
              type="button"
              onClick={() => setYear(year + 1)}
              disabled={year + 1 > maxYear}
              aria-label="Kiti metai"
            >
              ›
            </button>
          </div>

          <div className="month-picker-grid">
            {shortMonthNames.map((name, index) => {
              const monthValue = toValue(year, index);
              const selected = monthValue === value;

              return (
                <button
                  type="button"
                  key={name}
                  className={selected ? "month-picker-selected" : ""}
                  disabled={isDisabled(monthValue)}
                  aria-pressed={selected}
                  aria-label={`${year} m. ${monthNames[index].toLowerCase()}`}
                  onClick={() => {
                    onChange(monthValue);
                    setOpen(false);
                  }}
                >
                  {name}
                </button>
              );
            })}
          </div>
        </div>
      )}
    </div>
  );
}

export default MonthPicker;
