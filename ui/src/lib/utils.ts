const DIGITS = ["۰", "۱", "۲", "۳", "۴", "۵", "۶", "۷", "۸", "۹"];

/** Convert western digits to Persian digits. */
export const fa = (v) =>
  v === null || v === undefined
    ? ""
    : String(v).replace(/\d/g, (n) => DIGITS[Number(n)]);

const pad = (n) => String(n).padStart(2, "0");

export const toISO = (d) =>
  `${d.getFullYear()}-${pad(d.getMonth() + 1)}-${pad(d.getDate())}`;
export const todayISO = () => toISO(new Date());

export function faDate(iso, full = false) {
  if (!iso) return "---";
  try {
    const [y, m, d] = iso.split("-").map(Number);
    const dt = y && m && d ? new Date(y, m - 1, d) : new Date(iso);
    return new Intl.DateTimeFormat(
      "fa-IR",
      full
        ? { weekday: "long", month: "long", day: "numeric" }
        : { month: "short", day: "numeric", year: "numeric" }
    ).format(dt);
  } catch {
    return iso;
  }
}

export function shortChartDate(iso) {
  try {
    const [y, m, d] = iso.split("-").map(Number);
    return new Intl.DateTimeFormat("fa-IR", {
      month: "short",
      day: "numeric",
    }).format(new Date(y, m - 1, d));
  } catch {
    return iso;
  }
}

export const fmtClock = (s) => `${pad(Math.floor(s / 60))}:${pad(s % 60)}`;

declare global {
  interface Window {
    webkitAudioContext: typeof AudioContext;
  }
}

export function playChime() {
  try {
    const Ctx = window.AudioContext || window.webkitAudioContext;
    if (!Ctx) return;
    const ctx = new Ctx();
    [523.25, 659.25, 783.99].forEach((freq, i) => {
      const osc = ctx.createOscillator();
      const gain = ctx.createGain();
      const t = ctx.currentTime + i * 0.13;
      osc.type = "sine";
      osc.frequency.setValueAtTime(freq, t);
      gain.gain.setValueAtTime(0.14, t);
      gain.gain.exponentialRampToValueAtTime(0.001, t + 0.42);
      osc.connect(gain);
      gain.connect(ctx.destination);
      osc.start(t);
      osc.stop(t + 0.44);
    });
  } catch {
    /* silent fallback */
  }
}
