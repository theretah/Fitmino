import {
  createContext,
  useCallback,
  useContext,
  useEffect,
  useMemo,
  useState,
  type ReactNode,
} from "react";
import { X } from "lucide-react";
import { fmtClock, playChime } from "../lib/utils";
import { useUI } from "./UIProvider";

export interface TimerContextValue {
  remaining: number;
  running: boolean;
  openTimer: (seconds?: number | null, label?: string | null, autoStart?: boolean) => void;
}

const TimerContext = createContext<TimerContextValue | null>(null);

export const useTimer = (): TimerContextValue => {
  const context = useContext(TimerContext);
  if (!context) throw new Error("useTimer must be used within TimerProvider");
  return context;
};

const RING_LEN = 2 * Math.PI * 76;
const PRESETS = [30, 60, 90, 120];

/** Holds the rest-timer state, exposes openTimer(), and renders the timer modal. */
interface TimerProviderProps { children: ReactNode; }

export function TimerProvider({ children }: TimerProviderProps) {
  const { showToast } = useUI();
  const [open, setOpen] = useState(false);
  const [total, setTotal] = useState(90);
  const [remaining, setRemaining] = useState(90);
  const [running, setRunning] = useState(false);
  const [label, setLabel] = useState("استراحت بین ست‌ها");

  useEffect(() => {
    if (!running) return undefined;
    const id = setInterval(() => setRemaining((r) => Math.max(0, r - 1)), 1000);
    return () => clearInterval(id);
  }, [running]);

  useEffect(() => {
    if (running && remaining === 0) {
      setRunning(false);
      playChime();
      showToast("زمان استراحت تمام شد! آماده ست بعدی هستید.", "success");
    }
  }, [running, remaining, showToast]);

  const setTimer = useCallback((sec: number, newLabel?: string | null) => {
    setRunning(false);
    setTotal(sec);
    setRemaining(sec);
    if (newLabel) setLabel(newLabel);
  }, []);

  const openTimer = useCallback(
    (sec: number | null = null, newLabel: string | null = null, auto = false) => {
      if (sec) setTimer(sec, newLabel);
      setOpen(true);
      if (auto) setRunning(true);
    },
    [setTimer]
  );

  const toggle = () => {
    if (running) {
      setRunning(false);
      return;
    }
    if (remaining <= 0) setRemaining(total);
    setRunning(true);
  };

  const value = useMemo(
    () => ({ remaining, running, openTimer }),
    [remaining, running, openTimer]
  );
  const progress = total ? remaining / total : 0;

  return (
    <TimerContext.Provider value={value}>
      {children}

      {open && (
        <div
          className="fixed inset-0 z-50 flex items-center justify-center p-4 bg-black/80 backdrop-blur-md"
          onClick={(e) => e.target === e.currentTarget && setOpen(false)}
        >
          <div className="glass-card rounded-3xl w-full max-w-sm p-6 border border-cyan-400/30 view-enter relative">
            <button
              type="button"
              aria-label="بستن"
              onClick={() => setOpen(false)}
              className="absolute top-4 left-4 w-9 h-9 rounded-xl bg-white/5 hover:bg-white/10 text-slate-400 hover:text-white flex items-center justify-center transition"
            >
              <X className="w-4 h-4" />
            </button>

            <div className="text-center">
              <span className="inline-flex items-center gap-1.5 px-3 py-1 rounded-full text-[11px] font-bold bg-cyan-500/15 text-cyan-300 border border-cyan-400/30">
                <span className="w-2 h-2 rounded-full bg-cyan-400 animate-pulse" />
                تایمر استراحت بین ست‌ها
              </span>
              <p className="text-xs text-slate-400 mt-2 truncate px-4">
                {label}
              </p>

              <div className="relative w-48 h-48 mx-auto my-5 flex items-center justify-center">
                <svg className="w-full h-full -rotate-90" viewBox="0 0 180 180">
                  <defs>
                    <linearGradient
                      id="neonRingGrad"
                      x1="0%"
                      y1="0%"
                      x2="100%"
                      y2="100%"
                    >
                      <stop offset="0%" stopColor="#00F5A0" />
                      <stop offset="100%" stopColor="#06B6D4" />
                    </linearGradient>
                  </defs>
                  <circle
                    cx="90"
                    cy="90"
                    r="76"
                    stroke="rgba(255,255,255,0.08)"
                    strokeWidth="10"
                    fill="none"
                  />
                  <circle
                    cx="90"
                    cy="90"
                    r="76"
                    stroke="url(#neonRingGrad)"
                    strokeWidth="10"
                    fill="none"
                    strokeLinecap="round"
                    strokeDasharray={RING_LEN}
                    strokeDashoffset={RING_LEN * (1 - progress)}
                    style={{
                      transition: "stroke-dashoffset 0.35s linear",
                      filter: "drop-shadow(0 0 10px rgba(0,245,160,0.65))",
                    }}
                  />
                </svg>
                <div className="absolute inset-0 flex flex-col items-center justify-center">
                  <span className="text-4xl font-black text-white tabular-nums tracking-tight">
                    {fmtClock(remaining)}
                  </span>
                  <span className="text-xs font-semibold text-emerald-400 mt-1">
                    {running
                      ? "در حال شمارش..."
                      : remaining === 0
                      ? "زمان استراحت تمام شد!"
                      : "آماده"}
                  </span>
                </div>
              </div>

              <div className="grid grid-cols-4 gap-2 mb-5">
                {PRESETS.map((p) => (
                  <button
                    key={p}
                    type="button"
                    onClick={() => setTimer(p, "استراحت بین ست‌ها")}
                    className={`min-h-[40px] rounded-xl text-xs transition tabular-nums ${
                      p === total
                        ? "font-extrabold bg-emerald-500/15 text-emerald-300 border border-emerald-400/45"
                        : "font-bold bg-white/5 hover:bg-emerald-500/15 text-slate-300 border border-white/10"
                    }`}
                  >
                    {new Intl.NumberFormat("fa-IR").format(p)}ث
                  </button>
                ))}
              </div>

              <div className="flex items-center gap-2.5">
                <button
                  type="button"
                  onClick={toggle}
                  className="flex-1 btn-neon min-h-[46px] rounded-2xl text-sm"
                >
                  {running
                    ? "توقف"
                    : remaining === 0
                    ? "شروع مجدد"
                    : "شروع تایمر"}
                </button>
                <button
                  type="button"
                  onClick={() => setTimer(total, label)}
                  className="px-4 min-h-[46px] rounded-2xl text-xs font-bold bg-white/5 hover:bg-white/10 border border-white/10 text-slate-300 transition"
                >
                  ریست
                </button>
              </div>
            </div>
          </div>
        </div>
      )}
    </TimerContext.Provider>
  );
}
